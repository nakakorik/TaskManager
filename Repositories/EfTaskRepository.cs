
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using TaskManager_new.Data;
using TaskManager_new.Models;
using TaskManager_new.Services;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;

namespace TaskManager_new.Repositories;

public class EfTaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public EfTaskRepository(AppDbContext context)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
    }

    public void AddTask(TaskItem task)
    {
        if (task == null)
            throw new ArgumentNullException(nameof(task));

        _context.Tasks.Add(task);
        _context.SaveChanges();
    }
    public void ToggleTask(int taskId)
    {
        TaskItem task = _context.Tasks.Find(taskId);

        if (task == null)
        {
            return;
        }
        task.ChangeIsDone(!task.IsDone);
        _context.SaveChanges();
    }

    public bool DeleteTask(int taskId)
    {
        TaskItem task = _context.Tasks.Find(taskId);

        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        _context.SaveChanges();

        return true;
    }

    public List<TaskItem> GetAllTasks()
    {
       
        return _context.Tasks
            .AsNoTracking()
            .ToList();
    }

    public ITaskIterator<TaskItem> CreateIterator()
    {
        return new TaskListIterator(GetAllTasks());
    }
}
