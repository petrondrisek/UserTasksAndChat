namespace UserTasksAndChat.Domain.Entities
{
    public class MissionUser
    {
        public Guid Id { get; private set; }
        public Guid MissionId { get; private set; }
        public Mission? Mission { get; private set; } = null;
        public Guid UserId { get; private set; }
        public User? User { get; private set; } = null;
        public MissionUserType Type { get; private set; } = MissionUserType.Viewer;
        public DateTime LastVisitAt { get; private set; } = DateTime.UtcNow;

        private MissionUser() { } // EF

        public MissionUser(Guid missionId, Guid userId, MissionUserType type, Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            MissionId = missionId;
            UserId = userId;
            Type = type;
        }

        public void Update(MissionUserType type)
        {
            Type = type;
        }

        public void UpdateLastVisit()
        {
            LastVisitAt = DateTime.UtcNow;
        }

    }
}
