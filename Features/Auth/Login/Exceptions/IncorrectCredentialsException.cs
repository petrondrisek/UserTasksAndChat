namespace UserTasksAndChat.Features.Auth.Login.Exceptions
{
    public class IncorrectCredentialsException: ValidationException
    {
        public IncorrectCredentialsException()
            : base("Incorrect user or password. Try again.")
        { }
    }
}
