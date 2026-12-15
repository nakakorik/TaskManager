
using Microsoft.EntityFrameworkCore;
using TaskManager_new.Models;

namespace TaskManager_new.Data;

public class AppDbContext : DbContext
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");

            entity.HasKey(task => task.Id);

            // SQL Server будет самостоятельно генерировать ID
            entity.Property(task => task.Id)
                .UseIdentityColumn();

            entity.Property(task => task.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(task => task.Priority)
                .IsRequired();

            entity.Property(task => task.IsDone)
                .IsRequired();

            entity.Property(task => task.CreatedAt)
                .IsRequired();

            entity.Property(task => task.Deadline)
                .IsRequired(false);
            entity.Property(task => task.IsUrgent)
                .HasColumnName("IsUrgent")
                .IsRequired();

            // Хранение наследников в одной таблице
            entity.HasDiscriminator<string>("TaskType")
                .HasValue<SimpleTaskItem>("Simple")
                .HasValue<RecurringTaskItem>("Recurring");

        });

        modelBuilder.Entity<RecurringTaskItem>()
            .Property(task => task.RepeatInterval)
            .HasColumnName("RepeatInterval");
    }
}
