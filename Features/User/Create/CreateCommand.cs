
namespace UserTasksAndChat.Features.User.Create
{
    public record CreateCommand(
        string Username,
        string Email
    ): IRequest<CreateResult>;
}
