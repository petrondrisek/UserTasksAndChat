using MediatR;
using UserTasksAndChat.Features._Shared;

namespace UserTasksAndChat.Features.Mission.GetUserMission
{
    public class GetUserMissionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.Map("/api/mission/get", async (IMediator mediator, [AsParameters] GetUserMissionQuery query, CancellationToken ct) =>
            {
                var result = await mediator.Send(query, ct);

                return Results.Ok(result);
            })
            .RequireAuthorization();
        }
    }
}
