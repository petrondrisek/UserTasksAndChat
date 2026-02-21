namespace UserTasksAndChat.Features.User.Delete
{
    public class DeleteEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/user/delete/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new DeleteCommand(id));

                return Results.NoContent();
            })
            .HasPermission(UserPermission.ManageUsers);
        }
    }
}
