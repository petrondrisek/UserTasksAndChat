namespace UserTasksAndChat.Infrastructure.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<Mission> Missions { get; set; } = null!;
        public DbSet<MissionFile> MissionFiles { get; set; } = null!;
        public DbSet<MissionChat> MissionChats { get; set; } = null!;
        public DbSet<MissionTag> MissionTags { get; set; } = null!;
        public DbSet<MissionUser> MissionUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Admin account
            modelBuilder.Entity<User>().HasData(new
            {
                Id = Guid.Parse("B6D21652-30B1-46E0-9519-E06560A6E3B9"),
                Username = "admin",
                Email = "admin@admin.cz",
                Permissions = new List<UserPermission> { UserPermission.User, UserPermission.ManageUsers, UserPermission.ManageMissions },
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true,
            });

            // Entity Relations and indexes
            modelBuilder.Entity<MissionTag>(builder =>
            {
                // Primary key MissionId + tag name to prevent duplicity
                builder.HasKey(mt => new { mt.MissionId, mt.Name });

                builder.Property(mt => mt.Name)
                .HasMaxLength(100)
                .IsRequired();

                // 1 Mission : N MissionTag - Cascade delete
                builder.HasOne(t => t.Mission)
                       .WithMany(m => m.Tags)
                       .HasForeignKey(t => t.MissionId)
                       .OnDelete(DeleteBehavior.Cascade);

                // Index on tag name
                builder.HasIndex(t => t.Name);
            });

            modelBuilder.Entity<MissionFile>(builder =>
            {
                // 1 Mission: N MissionFile - Cascade set null (has to be deleted from drive, then from db)
                builder.HasOne(f => f.Mission)
                       .WithMany(m => m.Files)
                       .HasForeignKey(f => f.MissionId)
                       .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<MissionChat>(builder =>
            {
                // 1 Mission : N MissionChat - Cascade delete
                builder.HasOne(c => c.Mission)
                       .WithMany(m => m.Messages)
                       .HasForeignKey(c => c.MissionId)
                       .OnDelete(DeleteBehavior.Cascade);

                // Index Mission ID + Created time
                builder.HasIndex(c => new { c.MissionId, c.CreatedAt });
            });

            modelBuilder.Entity<MissionChat>(builder =>
            {
                // 1 User : N MissionChat - Cascade delete
                builder.HasOne(chat => chat.User) 
                       .WithMany()
                       .HasForeignKey(chat => chat.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MissionUser>(builder =>
            {
                // Primary key MissionId+UserId - preventing duplicity
                builder.HasKey(mu => new { mu.MissionId, mu.UserId });

                // 1 Mission : N users - Cascade mission delete
                builder.HasOne(mu => mu.Mission)
                       .WithMany(m => m.Users)
                       .HasForeignKey(mu => mu.MissionId)
                       .OnDelete(DeleteBehavior.Cascade);

                // Cascade user delete
                builder.HasOne(mu => mu.User)
                       .WithMany()
                       .HasForeignKey(mu => mu.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = await base.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
