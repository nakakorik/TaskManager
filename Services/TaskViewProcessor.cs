using System;
using System.Collections.Generic;
using System.Linq;
using TaskManager_new.Models;

namespace TaskManager_new.Services;

    // Iterator: последовательный обход списка задач
    public interface ITaskIterator<T>
    {
        bool HasNext();
        T Next();
    }

    public class TaskListIterator : ITaskIterator<TaskItem>
    {
        private readonly IList<TaskItem> _tasks;
        private int _position;

        public TaskListIterator(IList<TaskItem> tasks)
        {
            _tasks = tasks ?? new List<TaskItem>();
            _position = 0;
        }

        public bool HasNext()
        {
            return _position < _tasks.Count;
        }

        public TaskItem Next()
        {
            if (!HasNext())
            {
                throw new InvalidOperationException(
                    "В списке больше нет задач.");
            }

            return _tasks[_position++];
        }
    }

    // Strategy: интерфейс фильтрации
    public interface ITaskFilterStrategy
    {
        IEnumerable<TaskItem> Filter(IEnumerable<TaskItem> tasks);
    }

    public class AllTasksFilterStrategy : ITaskFilterStrategy
    {
        public IEnumerable<TaskItem> Filter(IEnumerable<TaskItem> tasks)
        {
            return tasks;
        }
    }

    public class CompletedTasksFilterStrategy : ITaskFilterStrategy
    {
        public IEnumerable<TaskItem> Filter(IEnumerable<TaskItem> tasks)
        {
            return tasks.Where(task => task.IsDone);
        }
    }

    public class PendingTasksFilterStrategy : ITaskFilterStrategy
    {
        public IEnumerable<TaskItem> Filter(IEnumerable<TaskItem> tasks)
        {
            return tasks.Where(task => !task.IsDone);
        }
    }

    public class HighPriorityFilterStrategy : ITaskFilterStrategy
    {
        public IEnumerable<TaskItem> Filter(IEnumerable<TaskItem> tasks)
        {
            return tasks.Where(task => task.Priority >= 4);
        }
    }

    public class ImportantPendingFilterStrategy : ITaskFilterStrategy
    {
        public IEnumerable<TaskItem> Filter(IEnumerable<TaskItem> tasks)
        {
            return tasks.Where(task =>
                !task.IsDone && task.Priority >= 3);
        }
    }

    // Strategy: интерфейс сортировки
    public interface ITaskSortStrategy
    {
        IEnumerable<TaskItem> Sort(IEnumerable<TaskItem> tasks);
    }

    // Сначала невыполненные, затем выполненные.
    // Внутри каждой группы — по убыванию приоритета.
    public class StatusPrioritySortStrategy : ITaskSortStrategy
    {
        public IEnumerable<TaskItem> Sort(IEnumerable<TaskItem> tasks)
        {
            return tasks
                .OrderBy(task => task.IsDone)
                .ThenByDescending(task => task.Priority);
        }
    }

    public class CreatedDateSortStrategy : ITaskSortStrategy
    {
        public IEnumerable<TaskItem> Sort(IEnumerable<TaskItem> tasks)
        {
            return tasks.OrderByDescending(task => task.CreatedAt);
        }
    }

    public class NameSortStrategy : ITaskSortStrategy
    {
        public IEnumerable<TaskItem> Sort(IEnumerable<TaskItem> tasks)
        {
            return tasks.OrderBy(
                task => task.Name,
                StringComparer.CurrentCultureIgnoreCase);
        }
    }

    // Объединяет выбранные стратегии фильтрации и сортировки
    public class TaskViewProcessor
    {
        private ITaskFilterStrategy _filterStrategy;
        private ITaskSortStrategy _sortStrategy;

        public TaskViewProcessor()
        {
            _filterStrategy = new AllTasksFilterStrategy();
            _sortStrategy = new StatusPrioritySortStrategy();
        }

        public void SetFilterStrategy(ITaskFilterStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException("strategy");

            _filterStrategy = strategy;
        }

        public void SetSortStrategy(ITaskSortStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException("strategy");

            _sortStrategy = strategy;
        }

        public List<TaskItem> Process(IEnumerable<TaskItem> tasks)
        {
            if (tasks == null)
                return new List<TaskItem>();

            IEnumerable<TaskItem> filtered =
                _filterStrategy.Filter(tasks);

            IEnumerable<TaskItem> sorted =
                _sortStrategy.Sort(filtered);

            return sorted.ToList();
        }
    }
