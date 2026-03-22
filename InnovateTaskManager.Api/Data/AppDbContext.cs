using Api.Domain.Entities;
using Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<PriorityItem> Priorities => Set<PriorityItem>();
    public DbSet<ProcessItem> Processes => Set<ProcessItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(x => x.UserName)
            .IsUnique();

        modelBuilder.Entity<PriorityItem>()
            .HasIndex(x => x.Name)
            .IsUnique();

        modelBuilder.Entity<ProcessItem>()
            .HasIndex(x => x.Name)
            .IsUnique();

        modelBuilder.Entity<TaskItem>()
            .Property(x => x.Status)
            .HasConversion<string>();

        modelBuilder.Entity<TaskItem>()
            .HasIndex(x => x.AssignedToUserId);

        modelBuilder.Entity<TaskItem>()
            .HasIndex(x => x.ProcessId);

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

        modelBuilder.Entity<TaskItem>()
            .HasOne(x => x.AssignedToUser)
            .WithMany(x => x.AssignedTasks)
            .HasForeignKey(x => x.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>()
            .HasOne(x => x.CreatedByUser)
            .WithMany(x => x.CreatedTasks)
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProcessItem>()
            .HasOne(x => x.OwnerUser)
            .WithMany(x => x.OwnedProcesses)
            .HasForeignKey(x => x.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PriorityItem>().HasData(
            new PriorityItem { Id = 1, Name = "Low", Level = 1 },
            new PriorityItem { Id = 2, Name = "Medium", Level = 2 },
            new PriorityItem { Id = 3, Name = "High", Level = 3 });

        base.OnModelCreating(modelBuilder);
    }
}