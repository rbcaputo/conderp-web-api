using CondERP.Common.Services;
using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Resources.Types;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondERP.Events.Controllers
{
  [ApiController]
  [Route("[controller]")]
  [Authorize]
  public class EventsController(ISessionContext sessionContext, ILogger<EventsController> logger) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    [HttpGet]
    public async Task StreamEvents()
    {
      if (!Request.Headers.Accept.ToString().Contains("text/event-stream"))
      {
        //Response.Redirect("https://localhost:5200/home");
        return;
      }

      Response.Headers.Append("Content-Type", "text/event-stream");
      Response.Headers.Append("Cache-Control", "no-cache");
      Response.Headers.Append("Connection", "keep-alive");
      Response.Headers.Append("Access-Control-Allow-Origin", "https://localhost:4200");
      Response.Headers.Append("Access-Control-Allow-Credentials", "true");

      string userRole = sessionContext.GetSessionRole();

      if (!Enum.TryParse(userRole, ignoreCase: false, out UserType userType))
      {
        Response.StatusCode = StatusCodes.Status401Unauthorized;

        await Response.Body.FlushAsync(HttpContext.RequestAborted);

        return;
      }

      SseConnectionManager.AddClient(userType, Response);

      try
      {
        while (!HttpContext.RequestAborted.IsCancellationRequested)
        {
          await Response.WriteAsync(": keep-alive\n\n");
          await Response.Body.FlushAsync(HttpContext.RequestAborted);
          await Task.Delay(TimeSpan.FromSeconds(15), HttpContext.RequestAborted);
        }
      }
      catch (TaskCanceledException)
      {
        // Expected on client disconnect.
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in SSE stream StreamEvents() | ROLE: {Role}", _typeGetter(e), userRole);
      }
      finally
      {
        SseConnectionManager.RemoveClient(userType, Response);
      }
    }
  }
}
