using Microsoft.AspNetCore.SignalR;

namespace UserTasksAndChat.Infrastructure.Configuration
{
    public class HubExceptionHandler: IHubFilter
    {
        private readonly ILogger<HubExceptionHandler> _logger;

        public HubExceptionHandler(ILogger<HubExceptionHandler> logger) => _logger = logger;

        public async ValueTask<object?> InvokeMethodAsync(
            HubInvocationContext invocationContext,
            Func<HubInvocationContext, 
            ValueTask<object?>> next
        ) {
            try
            {
                return await next(invocationContext);
            }
            catch (ValidationException ex)
            {
                throw new HubException("Validation Error", ex);
            }
            catch (UnauthorizedException ex)
            {
                throw new HubException("Unauthorized", ex);
            }
            catch (NotFoundException ex)
            {
                throw new HubException("Not Found", ex);
            }
            catch (ForbiddenException ex)
            {
                throw new HubException("Forbidden", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[HubExceptionHandler] Catched server error.");
                throw new HubException("Server Error");
            }
        }
    }
}
