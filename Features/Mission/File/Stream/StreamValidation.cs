namespace UserTasksAndChat.Features.Mission.Files.Stream
{
    public class StreamValidation: AbstractValidator<StreamQuery>
    {
        public StreamValidation()
        {
            RuleFor(x => x.MissionFileId).NotEmpty();
        }
    }
}
