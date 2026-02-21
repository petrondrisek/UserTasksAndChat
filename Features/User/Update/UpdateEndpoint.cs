namespace UserTasksAndChat.Features.User.Update
{
    public class UpdateEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPatch("/api/user/update/{id:guid}", async (Guid id, IMediator mediator, UpdateCommand command) =>
            {
                var result = await mediator.Send(command with { UserId = id });

                return Results.Ok(result);
            })
            .HasPermission(UserPermission.ManageUsers);
        }
    }
}
