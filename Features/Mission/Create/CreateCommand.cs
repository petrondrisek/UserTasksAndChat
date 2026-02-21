namespace UserTasksAndChat.Features.Mission.Create
{
    public record CreateCommand(
        string Title,
        string Description,
        DateTime? Deadline = null,
        string[] Tags = null!,
        MissionUserDto[] Users = null!,
        MissionFileDto[] Files = null!
    ): IRequest<CreateResult>;
}
