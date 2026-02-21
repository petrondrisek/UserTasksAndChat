namespace UserTasksAndChat.Features.Mission.Files.Download
{
    public class DownloadEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/mission/file/{id:guid}/download", async (Guid id, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new DownloadQuery(id));

                return Results.File(
                    result.PublicPath, 
                    fileDownloadName: result.FileName, 
                    contentType: result.ContentType
                    );
            }).RequireAuthorization();
        }
    }
}
