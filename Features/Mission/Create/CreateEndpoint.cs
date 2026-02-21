namespace UserTasksAndChat.Features.Mission.Create
{
    public class CreateEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/mission/create", async (IMediator mediator, CreateCommand command, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);

                return Results.Ok(result);
            })
            .HasPermission(UserPermission.ManageMissions);
        }
    }
}
