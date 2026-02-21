namespace UserTasksAndChat.Features.MissionChat.Delete
{
    public class DeleteValidation: AbstractValidator<DeleteCommand>
    {
        public DeleteValidation() {
            RuleFor(x => x.MissionChatId).NotEmpty();
        }
    }
}
