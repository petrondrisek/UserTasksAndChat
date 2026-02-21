namespace UserTasksAndChat.Features.Auth.Logout
{
    public class LogoutEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/auth/logout", async (IMediator mediator, LogoutCommand command) =>
            {
                await mediator.Send(command);

                return Results.NoContent();
            })
            .RequireAuthorization();
        }
    }
}
