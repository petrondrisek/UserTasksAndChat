using MediatR;
using UserTasksAndChat.Domain.Services.User;
using UserTasksAndChat.Features._Shared;

namespace UserTasksAndChat.Features.Auth.RefreshToken
{
    public class RefreshTokenEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/auth/refresh-token", async (IMediator mediator, RefreshTokenCommand command, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);

                return Results.Ok(result);
            });
        }
    }
}
