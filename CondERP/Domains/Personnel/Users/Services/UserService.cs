using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Personnel.Users.Dtos;
using CondERP.Domains.Personnel.Users.Mappers;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Personnel.Users.Services
{
  public class UserService(
    DataContext dataContext,
    IPasswordHasher<UserModel> passwordHasher,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<UserService> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : IUserService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.Administrator];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.User;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<UserGetDto> AddUserAsync(UserPostDto userPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <UserModel> to database async | DTO: {@UserPostDto}", _sessionEmail, userPostDto);

        // Map {userPostDto} to new <UserModel>.
        UserModel userModel = UserMapper.MapUserPostDtoToModel(userPostDto);
        // Hash {userPostDto} [Password] value.
        userModel.PasswordHash = passwordHasher.HashPassword(userModel, userPostDto.Password);

        // Add {userModel} to database and commit changes.
        await dataContext.Users.AddAsync(userModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <UserModel> to database async | MODEL: {@UserModel} | DTO: {UserPostDto}",
          _sessionEmail,
          userModel,
          userPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          userModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeUser"], userModel.PublicId]
        ), cancellationToken);

        // Map {userModel} to new <UserGetDto>.
        return UserMapper.MapUserModelToGetDto(userModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddUserAsync(UserPostPutDto) | DTO: {@UserPostDto}", _typeGetter(e), userPostDto);
        throw;
      }
    }

    public async Task UpdateUserByPublicIdAsync(string userPublicId, UserPutDto userPutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found.
        UserModel userModel = await GetUserModelByPublicIdAsync(userPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{SessionEmail} attempting to update <UserModel> in database by [PublicId] async | DTO: {@UserPutDto} | MODEL: {@UserModel}",
           _sessionEmail,
          userPutDto,
          userModel
        );

        // Map {userPutDto} to existing <UserModel> and commit database changes.
        UserMapper.MapUserPutDtoToModel(userPutDto, userModel);
        // Hash {userPutDto} [Password] value.
        if (userPutDto.Password != null)
          userModel.PasswordHash = passwordHasher.HashPassword(userModel, userPutDto.Password);

        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully updated <UserModel> in database by [PublicId] async | MODEL: {@UserModel} | DTO: {@UserPutDto}",
          _sessionEmail,
          userModel,
          userPutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          userModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeUser"], userModel.PublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method UpdateUserByPublicIdAsync(string, UserPostPutDto) | PID: {UserPublicId} | DTO: {@UserPutDto}",
          _typeGetter(e), userPublicId, userPutDto);
        throw;
      }
    }

    public async Task RemoveUserByPublicIdAsync(string userPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // If user attempts to remove themselves throw exception.
        if (userPublicId == sessionContext.GetSessionPublicId())
          throw new InvalidOperationException(stringLocalizer["SameUserRemoveException"]);

        // Retrieve <UserModel> from database if found.
        UserModel userModel = await GetUserModelByPublicIdAsync(userPublicId, cancellationToken);

        // Log attempted database operation.
        logger.LogWarning("{SessionEmail} attempting to remove <UserModel> from database by [PublicId] async | MODEL: {@UserModel}", _sessionEmail, userModel);

        // Remove {userModel} from database and commit changes.
        dataContext.Users.Remove(userModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{SessionEmail} successfully removed <UserModel> from database by [PublicId] async | PID: {UserPublicId}", _sessionEmail, userPublicId);

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          userPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeUser"], userPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveUserByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        throw;
      }
    }

    // Http Get methods.
    // Single results.
    public async Task<UserGetDto> GetUserByPublicIdAsync(string userPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found and map to new <UserGetDto>.
        return UserMapper.MapUserModelToGetDto(await GetUserModelByPublicIdAsync(userPublicId, cancellationToken));
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetUserByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        throw;
      }
    }

    public async Task<UserGetDto> GetUserByCpfAsync(string userCpf, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found and map to new <UserGetDto>, otherwise throw exception.
        return await dataContext.Users
          .Select(u => UserMapper.MapUserModelToGetDto(u))
          .SingleOrDefaultAsync(u => EF.Functions.Like(u.Cpf, userCpf), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeUser"], userCpf]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetUserByCpfAsync(string) | CPF: {UserCpf}", _typeGetter(e), userCpf);
        throw;
      }
    }

    // List results.
    public async Task<List<UserGetDto>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
      try
      {
        return await dataContext.Users
          .Select(u => UserMapper.MapUserModelToGetDto(u))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType}, in method GetAllUsersAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<UserModel> GetUserModelByPublicIdAsync(string userPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <UserModel> from database if found, otherwise throw exception.
      return await dataContext.Users.SingleOrDefaultAsync(u => EF.Functions.Like(u.PublicId, userPublicId), cancellationToken)
        ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeUser"], userPublicId]);
    }
  }
}
