namespace UserTasksAndChat.Features.User.Create
{
    public class CreateEndpoint: IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/user/register", async (IMediator mediator, CreateCommand command) => {
                var result = await mediator.Send(command);

                return Results.Ok(result);
            })
            .HasPermission(UserPermission.ManageUsers);
        }
    }
}
