namespace UserTasksAndChat.Features.User.GetAll
{
    public class GetAllEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/user/get", async (IMediator mediator, [AsParameters] GetAllQuery query) =>
            {
                var result = await mediator.Send(query);

                return Results.Ok(result);
            })
            .HasPermission(UserPermission.ManageUsers);
        }
    }
}
