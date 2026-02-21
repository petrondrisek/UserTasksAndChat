namespace UserTasksAndChat.Domain.Entities
{
    public class MissionFile
    {
        public Guid Id { get; private set; }
        public string TempPath { get; private set; }
        public string Name { get; private set; }
        public string? PublicPath { get; private set; } = null;
        public MissionFileState State { get; private set; } = MissionFileState.Pending;
        public Guid MissionId { get; private set; }
        public Mission? Mission { get; private set; } = null;

        private MissionFile() { } // EF

        public MissionFile(string tempPath, string name, Guid? id = null)
        {
            TempPath = tempPath;
            Name = name;
            Id = id ?? Guid.NewGuid();
        }

        public void SetUploaded(string publicPath)
        {
            TempPath = "";
            PublicPath = publicPath;
            State = MissionFileState.Uploaded;
        }

        public void SetFailed()
        {
            State = MissionFileState.Error;
        }

        public void SetDeleted()
        {
            State = MissionFileState.Deleted;
        }
    }
}
