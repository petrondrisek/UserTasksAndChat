namespace UserTasksAndChat.Domain.Entities
{
    public class MissionChat
    {
        public Guid Id { get; private set; }
        public string Message { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public Guid UserId { get; private set; }
        public User? User { get; private set; }
        public Guid MissionId { get; private set; }
        public Mission? Mission { get; private set; } = null;

        private MissionChat() { } //EF

        public MissionChat(Guid missionId, Guid userId, string message, Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            UserId = userId;
            MissionId = missionId;
            Message = message;
        }
    }
}
