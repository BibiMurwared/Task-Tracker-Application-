namespace TaskTracker.Api.Services
{
    using global::TaskTracker.Api.Models;
    using System.Collections.Generic;
    using TaskTracker.Models;

    namespace TaskTracker.Services
    {
        /// <summary>
        /// Defines the contract for managing task items in the TaskTracker application.
        /// This interface provides methods for retrieving, adding, updating, and deleting tasks.
        /// </summary>
        public interface ITaskRepository
        {
            /// <summary>
            /// Retrieves all tasks currently stored in the repository.
            /// </summary>
            /// <returns>
            /// An <see cref="IEnumerable{TaskItem}"/> containing all tasks.
            /// </returns>
            IEnumerable<TaskItem> GetAll();

            /// <summary>
            /// Retrieves a specific task by its unique ID.
            /// </summary>
            /// <param name="id">The unique identifier of the task.</param>
            /// <returns>
            /// A <see cref="TaskItem"/> if found; otherwise, <c>null</c>.
            /// </returns>
            TaskItem? GetById(int id);

            /// <summary>
            /// Adds a new task to the repository.
            /// </summary>
            /// <param name="task">The <see cref="TaskItem"/> to be added.</param>
            void Add(TaskItem task);

            /// <summary>
            /// Updates an existing task in the repository.
            /// </summary>
            /// <param name="task">The <see cref="TaskItem"/> containing updated information.</param>
            void Update(TaskItem task);

            /// <summary>
            /// Removes a task from the repository based on its ID.
            /// </summary>
            /// <param name="id">The unique identifier of the task to remove.</param>
            void Delete(int id);
        }
    }

}
