//FILE: TaskItem.cs
//AUTHOUR: Nicholas Reilly
//DATE: 2025-10-10
//DESCRIPTION: Class that defines the TaskItem and its correpsonding data members.

namespace TaskTracker.Api.Models
{
    /// <summary>
    /// Class that defines the TaskItem and its correpsonding data members
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Assignee { get; set; }
        public string? Priority { get; set; }
        public bool IsCompleted { get; set; }
    }
}

