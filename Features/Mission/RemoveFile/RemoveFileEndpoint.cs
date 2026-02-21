namespace UserTasksAndChat.Features.Mission.RemoveFile
{
    public class RemoveFileEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPatch("/api/mission/remove-file", async (IMediator mediator, RemoveFileCommand command, CancellationToken ct) =>
            {
                await mediator.Send(command, ct);

                return Results.NoContent();
            }).HasPermission(UserPermission.ManageMissions);
        }
    }
}
