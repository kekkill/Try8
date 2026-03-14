using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users
        {
            get
            {
                return Set<User>();
            }
        }

        public DbSet<TaskItem> Tasks
        {
            get
            {
                return Set<TaskItem>();
            }
        }

        public DbSet<PriorityItem> Priorities
        {
            get
            {
                return Set<PriorityItem>();
            }
        }

        public DbSet<ProcessItem> Processes
        {
            get
            {
                return Set<ProcessItem>();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(x => x.UserName)
                .IsUnique();

            modelBuilder.Entity<TaskItem>()
                .Property(x => x.Status)
                .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .HasOne(x => x.Priority)
                .WithMany()
                .HasForeignKey(x => x.PriorityId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TaskItem>()
                .HasOne(x => x.Process)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.ProcessId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PriorityItem>()
                .HasIndex(x => x.Name)
                .IsUnique();

            modelBuilder.Entity<PriorityItem>()
                .HasData(
                    new PriorityItem
                    {
                        Id = 1,
                        Name = "Low",
                        Level = 1
                    },
                    new PriorityItem
                    {
                        Id = 2,
                        Name = "Medium",
                        Level = 2
                    },
                    new PriorityItem
                    {
                        Id = 3,
                        Name = "High",
                        Level = 3
                    });

            modelBuilder.Entity<ProcessItem>()
                .HasIndex(x => new { x.OwnerUserId, x.Name })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}