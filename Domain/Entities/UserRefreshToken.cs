namespace UserTasksAndChat.Domain.Entities
{
    public class UserRefreshToken
    {
        public Guid Id { get; private set; }
        public string Token { get; private set; } = null!;
        public DateTime ExpiresAt { get; private set; }
        public Guid UserId { get; private set; }
        public User User { get; private set; } = null!;
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        private UserRefreshToken() { } //EF

        public UserRefreshToken(string token, Guid userId, DateTime expiresAt, Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            Token = token;
            UserId = userId;
            ExpiresAt = expiresAt;
        }
    }
}
