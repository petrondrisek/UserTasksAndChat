namespace UserTasksAndChat.Domain.Services
{
    public interface ITokenGenerator
    {
        string GenerateJwtToken(Entities.User user);
        string GenerateRefreshToken();
    }
}
