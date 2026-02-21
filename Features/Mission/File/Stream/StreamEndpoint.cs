namespace UserTasksAndChat.Features.Mission.Files.Stream
{
    public class StreamEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/mission/file/{id:guid}/stream", async (Guid id, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new StreamQuery(id));

                return Results.Stream(
                    result.FileStream,
                    result.ContentType,
                    result.FileName,
                    enableRangeProcessing: true);
            }).RequireAuthorization();
        }
    }
}
