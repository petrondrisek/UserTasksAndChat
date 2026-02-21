namespace UserTasksAndChat.Features.Mission.Files.Download
{
    public class DownloadValidation: AbstractValidator<DownloadQuery>
    {
        public DownloadValidation() { 
            RuleFor(x => x.MissionFileId).NotEmpty();
        }
    }
}
