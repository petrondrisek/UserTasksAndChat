namespace UserTasksAndChat.Features.User.GetAll
{
    public record GetAllResult(
        int Count, 
        IReadOnlyList<UserResponse> Users, 
        int Limit, 
        int Offset
    );
}
