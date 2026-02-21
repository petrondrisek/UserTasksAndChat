namespace UserTasksAndChat.Features.MissionChat.Join
{
    public class JoinValidation: AbstractValidator<JoinCommand>
    {
        public JoinValidation() { 
            RuleFor(x => x.MissionId).NotEmpty();
        }
    }
}
