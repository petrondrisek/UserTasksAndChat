namespace UserTasksAndChat.Features.Mission.Files.Info
{
    public class InfoEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/mission/file/{id:guid}/info", async (Guid id, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new InfoQuery(id));

                return Results.Ok(result);
            }).RequireAuthorization();
        }
    }
}
