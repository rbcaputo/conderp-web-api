using CondERP.Common.Services;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Data.Models;
using CondERP.Domains.Notifications.Dtos;
using CondERP.Domains.Notifications.Mappers;
using CondERP.Domains.Notifications.Models;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Domains.Personnel.Users.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CondERP.Domains.Notifications.Services
{
  public class NotificationService(
    DataContext dataContext,
    ILogger<NotificationService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    IUserGetterService userGetterService
  ) : INotificationService
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // JSON serializer options.
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      ReferenceHandler = ReferenceHandler.IgnoreCycles,
      DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task CreateAndBroadcastNotificationAsync(NotificationModel notificationModel, CancellationToken cancellationToken)
    {
      notificationModel.SendDate = DateOnly.FromDateTime(DateTime.UtcNow);

      dataContext.Notifications.Add(notificationModel);

      List<UserModel> users = await dataContext.Users
        .Where(u => notificationModel.ReceiverTypes.Contains(u.UserType))
        .ToListAsync(cancellationToken);

      notificationModel.UserNotifications.AddRange(users.Select(user =>
        new UserNotificationModel
        {
          UserId = user.Id,
          User = user,
          Seen = false
        })
      );

      await dataContext.SaveChangesAsync(cancellationToken);

      string notificationPayload = JsonSerializer.Serialize(new
      {
        notificationModel.PublicId,
        notificationModel.Name,
        notificationModel.ReceiverTypes,
        notificationModel.SendDate,
        notificationModel.EntityType,
        notificationModel.EntityPublicId,
        notificationModel.Title,
        notificationModel.Message
      }, _jsonOptions);

      foreach (UserType userType in notificationModel.ReceiverTypes)
      {
        IEnumerable<HttpResponse> domainClients = SseConnectionManager.GetDomainClients([userType]);

        await Task.WhenAll(domainClients.Select(async domainClient =>
        {
          try
          {
            await domainClient.WriteAsync($"event: Notification\ndata: {notificationPayload}\n\n", cancellationToken);
            await domainClient.Body.FlushAsync(cancellationToken);
          }
          catch
          {
            SseConnectionManager.RemoveClient(userType, domainClient);
          }
        }));
      }

      // Broadcast <DomainEvent> to all connected clients, regardless of [UserType] value.
      IEnumerable<(UserType UserType, HttpResponse HttpResponse)> clients = SseConnectionManager.GetAllClients();
      string domainEventPayload = JsonSerializer.Serialize(new { notificationModel.EntityType }, _jsonOptions);

      await Task.WhenAll(clients.Select(async client =>
      {
        try
        {
          await client.HttpResponse.WriteAsync($"event: DomainEvent\ndata: {domainEventPayload}\n\n", cancellationToken);
          await client.HttpResponse.Body.FlushAsync(cancellationToken);
        }
        catch
        {
          SseConnectionManager.RemoveClient(client.UserType, client.HttpResponse);
        }
      }));
    }

    public async Task<bool> ToggleUserNotificationSeenByPublicIdAsync(string userPublicId, string notificationPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found.
        UserModel userModel = await userGetterService.GetUserModelByPublicIdAsync(userPublicId, cancellationToken);
        // Retrieve <NotificationModel> from database if found.
        NotificationModel notificationModel = await GetNotificationModelByPublicIdAsync(notificationPublicId, cancellationToken);
        // Retrieve <UserNotificationModel> from database if found, othwerwise throw exception.
        UserNotificationModel userNotification = await dataContext.UserNotifications.SingleOrDefaultAsync(un => un.UserId == userModel.Id &&
          un.NotificationId == notificationModel.Id, cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeNotification"], notificationPublicId]);

        // Toggle {userNotification} [Seen] value.
        userNotification.Seen = !userNotification.Seen;

        // Commit database changes.
        await dataContext.SaveChangesAsync(cancellationToken);

        return userNotification.Seen;
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(
          e,
          "{ExceptionType} in method ToggleUserNotificationSeenByPublicIdAsync(string, string) | USER_PID: {UserPublicId} | NOTIFICATION_PID: {NotificationPublicId}",
          _typeGetter(e),
          userPublicId,
          notificationPublicId
        );
        throw;
      }
    }

    public async Task<List<NotificationGetDto>> GetAllUserNotificationsByPublicIdAsync(string userPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found.
        UserModel userModel = await userGetterService.GetUserModelByPublicIdAsync(userPublicId, cancellationToken);

        // Map <UserNotificationModel> to <NotificationGetDto>.
        return await dataContext.UserNotifications
          .Include(un => un.Notification)
          .Where(un => un.UserId == userModel.Id)
          .Select(un => NotificationMapper.MapNotificationModelToGetDto(un))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllUserNotificationsByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        throw;
      }
    }

    public async Task<int> GetUnseenNotificationsCountByPublicIdAsync(string userPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found.
        UserModel userModel = await userGetterService.GetUserModelByPublicIdAsync(userPublicId, cancellationToken);

        return await dataContext.UserNotifications
          .Where(un => un.UserId == userModel.Id && !un.Seen)
          .CountAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetUnseenNotificationsCountByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        throw;
      }
    }

    private async Task<NotificationModel> GetNotificationModelByPublicIdAsync(string notificationPublicId, CancellationToken cancellationToken)
    {
      return await dataContext.Notifications.SingleOrDefaultAsync(n => EF.Functions.Like(n.PublicId, notificationPublicId), cancellationToken)
        ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeNotification"], notificationPublicId]);
    }
  }
}

