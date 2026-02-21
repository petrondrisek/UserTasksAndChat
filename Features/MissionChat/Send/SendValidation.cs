namespace UserTasksAndChat.Features.MissionChat.Send
{
    public class SendValidation: AbstractValidator<SendCommand>
    {
        public SendValidation() { 
            RuleFor(x => x.Message)
                .NotEmpty()
                .MinimumLength(10)
                .MaximumLength(300);

            RuleFor(x => x.MissionId)
                .NotEmpty();
        }
    }
}
