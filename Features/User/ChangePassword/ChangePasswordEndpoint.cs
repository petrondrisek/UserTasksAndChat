namespace UserTasksAndChat.Features.User.ChangePassword
{
    public class ChangePasswordEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPatch("/api/user/change-password", async (IMediator mediator, ChangePasswordCommand command, ICurrentUserService user) =>
            {
                var result = await mediator.Send(command with { UserId = user.UserId });

                return Results.NoContent();
            })
            .RequireAuthorization();
        }
    }
}
