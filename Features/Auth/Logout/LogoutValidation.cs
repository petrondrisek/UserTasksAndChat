namespace UserTasksAndChat.Features.Auth.Logout
{
    public class LogoutValidation: AbstractValidator<LogoutCommand>
    {
        public LogoutValidation()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty();
        }
    }
}
