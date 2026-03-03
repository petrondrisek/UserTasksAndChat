namespace UserTasksAndChat.Domain.Entities
{
    public class Mission
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? Deadline { get; private set; } = null;
        public bool IsCompleted { get; private set; } = false;
        public ICollection<MissionTag> Tags { get; private set; } = new List<MissionTag>();
        public ICollection<MissionFile> Files { get; private set; } = new List<MissionFile>();
        public ICollection<MissionChat> Messages { get; private set; } = new List<MissionChat>();
        public ICollection<MissionUser> Users { get; private set; } = new List<MissionUser>();

        private Mission() { } // EF

        public Mission(string title, string description, Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            Title = title;
            Description = description;
        }

        public void Update(string title, string description, DateTime? deadline = null)
        {
            Title = title;
            Description = description;
            Deadline = deadline;
        }

        public void SetCompleted(bool isCompleted)
        {
            IsCompleted = isCompleted;
        }

        public void SyncTags(IEnumerable<string> newTags)
        {
            var toAdd = newTags.Except(Tags.Select(t => t.Name)).ToList();
            var toDelete = Tags.Where(t => !newTags.Contains(t.Name)).ToList();

            foreach( var t in toAdd )
            {
                Tags.Add(new MissionTag(t, Id));
            }

            foreach( var t in toDelete)
            {
                Tags.Remove(t);
            }
        }

        public void SyncUsers(IReadOnlyList<MissionUserDto> newUsers, Guid author)
        {
            var newUsersIds = Users.Select(u => u.UserId).ToList();
            var currentUsersIds = Users.Select(u => u.UserId).ToList();

            var toAdd = newUsers.ExceptBy(currentUsersIds, u => u.UserId).ToList();
            var toDelete = Users.ExceptBy(newUsersIds, u => u.UserId).ToList();
            var toUpdate = newUsers.Join(Users, req => req.UserId, db => db.UserId, (req, db) => new { Request = req, Db = db })
                                   .Where(x => x.Request.Type != x.Db.Type)
                                   .ToList();
            
            foreach(var u in toDelete)
            {
                if (u.UserId == author) continue;
                Users.Remove(u);
            }

            foreach (var u in toAdd)
            {
                Users.Add(new MissionUser(Id, u.UserId, u.Type));
            }

            foreach(var u in toUpdate)
            {
                u.Db.Update(u.Request.Type);
            }
        }

        public void AddFiles(IReadOnlyList<MissionFileDto> files)
        {
            foreach (var file in files)
            {
                Files.Add(new MissionFile(file.TempPath, file.Filename));
            }
        }
    }
}
