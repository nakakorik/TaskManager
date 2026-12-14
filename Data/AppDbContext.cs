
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

            // Хранение наследников в одной таблице
            entity.HasDiscriminator<string>("TaskType")
                .HasValue<SimpleTaskItem>("Simple")
                //.HasValue<UrgentTaskItem>("Urgent")
                .HasValue<RecurringTaskItem>("Recurring");
            entity.Property(task => task.isUrgent)
                    .IsRequired();
            // Category и Note будут колонками таблицы Tasks
            //entity.OwnsOne(task => task.Metadata, metadata =>
            //{
            //    metadata.Property(item => item.Category)
            //        .HasColumnName("Category")
            //        .HasMaxLength(100)
            //        .IsRequired();

            //    metadata.Property(item => item.Note)
            //        .HasColumnName("Note")
            //        .HasMaxLength(2000)
            //        .IsRequired();
            //});

            //entity.Navigation(task => task.Metadata)
            //    .IsRequired();
        });

        modelBuilder.Entity<RecurringTaskItem>()
            .Property(task => task.RepeatInterval)
            .HasColumnName("RepeatInterval");
    }
}
