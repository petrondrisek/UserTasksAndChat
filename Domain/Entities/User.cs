namespace UserTasksAndChat.Domain.Entities
{
    [Index(nameof(Username), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        public Guid Id { get; private set; }
        public string Username { get; private set; }
        public string? FirstName { get; private set; } = null;
        public string? LastName { get; private set; } = null;
        public string Email { get; private set; }
        public string? Password { get; private set; } = null;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public bool IsActive { get; private set; } = true;
        public IReadOnlyList<UserPermission> Permissions { get; private set; } = new List<UserPermission> { UserPermission.User };

        private User() { } // EF

        public User(string username, string email, Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            Username = username;
            Email = email;
        }

        public void Update(string firstName, string lastName, string email, bool isActive, IReadOnlyList<UserPermission> permissions)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            IsActive = isActive;
            Permissions = permissions;
        }

        public void UpdatePassword(string newHashedPassword)
        {
            Password = newHashedPassword;
        }

        public void ResetPassword()
        {
            Password = null;
        }
    }
}
