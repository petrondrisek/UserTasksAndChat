namespace UserTasksAndChat.Features.Mission.Get
{
    public class GetEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/mission/{missionId:guid}", async (Guid missionId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetQuery(missionId), ct);

                return Results.Ok(result);
            }).RequireAuthorization();
        }
    }
}
