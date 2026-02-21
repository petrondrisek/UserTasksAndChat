using MediatR;
using UserTasksAndChat.Features._Shared;

namespace UserTasksAndChat.Features.Auth.Login
{
    public class LoginEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/auth/login", async (IMediator mediator, LoginCommand command) =>
            {
                var result = await mediator.Send(command);

                return Results.Ok(result);
            });
        }
    }
}
