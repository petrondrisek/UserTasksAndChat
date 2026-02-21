namespace UserTasksAndChat.Domain.Entities
{
    public class MissionTag
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public Guid MissionId { get; private set; }
        public Mission? Mission { get; private set; }

        private MissionTag() { } // EF

        public MissionTag(string name, Guid missionId, Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            Name = name;
            MissionId = missionId;
        }
    }
}
