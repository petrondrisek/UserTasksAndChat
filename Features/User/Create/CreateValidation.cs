namespace UserTasksAndChat.Features.User.Create
{
    public class CreateValidation: AbstractValidator<CreateCommand>
    {
        public CreateValidation() {
            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(32)
                .MinimumLength(3)
                .Matches(@"^[a-zA-Z0-9_]+$")
                .WithMessage("Username can only contain letters, numbers, and underscores.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();
        }
    }
}
