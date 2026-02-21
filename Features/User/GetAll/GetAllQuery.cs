namespace UserTasksAndChat.Features.User.GetAll
{
    public record GetAllQuery(
        int Limit = 10,
        int Offset = 0,
        string? Search = null
    ): IRequest<GetAllResult>;
}
