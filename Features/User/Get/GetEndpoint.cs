namespace UserTasksAndChat.Features.User.Get
{
    public class GetEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            // Current logged user
            app.MapGet("/api/user/me", (ICurrentUserService user) =>
            {
                return Results.Ok(new UserResponse(
                        user.UserId ?? Guid.Empty,
                        user.Username,
                        user.Email,
                        "", 
                        "",
                        user.Permissions
                ));
            })
            .RequireAuthorization();

            // Other user
            app.MapGet("/api/user/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new GetQuery(id));

                return Results.Ok(result);
            })
            .HasPermission(UserPermission.ManageUsers);
        }
    }
}
