namespace UserTasksAndChat.Common.Exceptions
{
    public class UnauthorizedException: Exception
    {
        public UnauthorizedException(string message)
            : base($"Unauthorized: {message}")
        { }
    }
}
