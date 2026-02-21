using FluentValidation;

namespace UserTasksAndChat.Features.Mission.RemoveFile
{
    public class RemoveFileValidation: AbstractValidator<RemoveFileCommand>
    {
        public RemoveFileValidation()
        {
            RuleFor(x => x.MissionFileId)
                .NotEmpty();
        }
    }
}
