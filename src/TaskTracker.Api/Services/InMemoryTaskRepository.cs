//FILE: InMemoryTaskRepository.cs
//AUTHOR: Nicholas Reilly
//DATE: 2025-10-10
//DESCRIPTION: Provides an in-memory implementation of the ITaskRepository interface for managing task data.

using System.Collections.Generic;
using System.Linq;
using TaskTracker.Api.Models;

namespace TaskTracker.Services
{
    /// <summary>
    /// Provides an in-memory implementation of the <see cref="ITaskRepository"/> interface.
    /// This repository stores task data in a local list and is ideal for testing or development
    /// environments where persistent storage is not required.
    /// </summary>
    public class InMemoryTaskRepository : ITaskRepository
    {
        /// <summary>
        /// Internal list that stores all task items in memory.
        /// </summary>
        private readonly List<TaskItem> _tasks = new();

        /// <summary>
        /// Retrieves all tasks currently stored in memory.
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{TaskItem}"/> containing all stored tasks.
        /// </returns>
        public IEnumerable<TaskItem> GetAll() => _tasks;

        /// <summary>
        /// Retrieves a specific task from memory using its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the task to retrieve.</param>
        /// <returns>
        /// A <see cref="TaskItem"/> if found; otherwise, <c>null</c>.
        /// </returns>
        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        /// <summary>
        /// Adds a new task to the in-memory list.
        /// Automatically assigns a unique ID to the task based on the current list count.
        /// </summary>
        /// <param name="task">The <see cref="TaskItem"/> to add.</param>
        public void Add(TaskItem task)
        {
            task.Id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
            _tasks.Add(task);
        }

        /// <summary>
        /// Updates an existing task in the in-memory list.
        /// If the task does not exist, no changes are made.
        /// </summary>
        /// <param name="task">The <see cref="TaskItem"/> with updated details.</param>
        public void Update(TaskItem task)
        {
            var existing = GetById(task.Id);
            if (existing != null)
            {
                existing.Title = task.Title;
                existing.Description = task.Description;
                existing.Assignee = task.Assignee;
                existing.Priority = task.Priority;
                existing.IsCompleted = task.IsCompleted;
            }
        }

        /// <summary>
        /// Removes a task from the in-memory list based on its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the task to delete.</param>
        public void Delete(int id)
        {
            var task = GetById(id);
            if (task != null)
                _tasks.Remove(task);
        }
    }
}
