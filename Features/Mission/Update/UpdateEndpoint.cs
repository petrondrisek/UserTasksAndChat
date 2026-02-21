using UserTasksAndChat.Common.Configuration;

namespace UserTasksAndChat.Features.Mission.Update
{
    public class UpdateEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPatch("/api/mission/update", async (IMediator mediator, UpdateCommand command, CancellationToken ct) =>
            {
                await mediator.Send(command, ct);

                return Results.NoContent();
            }).HasPermission(UserPermission.ManageMissions);
        }
    }
}
