namespace UserTasksAndChat.Features.Auth.Login
{
    public class LoginValidation: AbstractValidator<LoginCommand>
    {
        public LoginValidation()
        {
            RuleFor(x => x.Username)
                .NotEmpty();
        }
    }
}
