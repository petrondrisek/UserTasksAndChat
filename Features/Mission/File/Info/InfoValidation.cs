namespace UserTasksAndChat.Features.Mission.Files.Info
{
    public class InfoValidation: AbstractValidator<InfoQuery>
    {
        public InfoValidation() { 
            RuleFor(x => x.MissionFileId).NotEmpty();
        }
    }
}
