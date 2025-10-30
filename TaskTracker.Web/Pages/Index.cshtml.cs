/*
 FILE     : Index.cshtml.cs
 PROJECT  : TaskTracker Web Application
 AUTHOR   : Josiah Williams, Bibi Murwared
 DATE     : 1015-10-30
 DESCRIPTION:This file contains the PageModel logic for the main Task Tracker page.
 Each method below (OnGet, OnPostAddTask, OnPostSearch, etc.) acts as a page handler.
 These handlers communicate with the Task Tracker API using HttpClient to retrieve, create, update, 
 or delete tasks. The results are stored in the model properties and displayed in Index.cshtml.
*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;
using TaskTracker.Api.Models;
using System.Net;
using System.Net.Http.Json;

namespace TaskTracker.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly HttpClient _http;

        [TempData] public string? FeedbackMessage { get; set; }

        //these variables connect the web page form with backend data
        public List<TaskItem> Tasks { get; set; } = new();
        public List<TaskItem> SearchResults { get; set; } = new();

        //Properties for creating anew task
        [BindProperty] public string? NewTaskTitle { get; set; }
        [BindProperty] public string? NewDescription { get; set; }
        [BindProperty] public string? NewAssignee { get; set; }
        [BindProperty] public string? NewPriority { get; set; }
        [BindProperty] public bool NewIsCompleted { get; set; }

        //Properties for updating a task
        [BindProperty] public int? UpdateTaskId { get; set; }
        [BindProperty] public TaskItem? TaskToUpdate { get; set; }

        //Properties for managing assignee and priority
        [BindProperty] public string? NewAssigneeName { get; set; }
        [BindProperty] public string? NewPriorityValue { get; set; }

        //search filters
        [BindProperty(SupportsGet = true)] public string? SearchAssignee { get; set; }

        /// <summary>
        /// This runs first when the page loads.
        /// It creates an HttpClient to talk with the API.
        /// </summary>
        public IndexModel(ILogger<IndexModel> logger, IHttpClientFactory factory)
        {
            _logger = logger;
            _http = factory.CreateClient("TaskApi");
        }

        /// <summary>
        /// Handles GET requests to the page. Loads all tasks
        /// </summary>
        public async Task OnGetAsync()
        {
            _logger.LogInformation("Loading tasks from API...");
            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            _logger.LogInformation("Loaded {Count} tasks", Tasks.Count);
        }

        /// <summary>
        /// Handles POST requests to the page. Creates a new task
        /// </summary>
        public async Task<IActionResult> OnPostAddTaskAsync()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                var newTask = new TaskItem
                {
                    Title = NewTaskTitle,
                    Description = NewDescription ?? "",
                    Assignee = string.IsNullOrWhiteSpace(NewAssignee) ? null : NewAssignee,
                    Priority = string.IsNullOrWhiteSpace(NewPriority) ? null : NewPriority,
                    IsCompleted = NewIsCompleted
                };

                _logger.LogInformation("Creating new task: {Title}", newTask.Title);
                var response = await _http.PostAsJsonAsync("api/tasks", newTask);
                
                if (response.IsSuccessStatusCode)
                    TempData["AddTaskMessage"] = "✅ Task added successfully.";
                else
                    TempData["AddTaskMessage"] = "⚠️ Could not add task.";
            }
            else
            {
                FeedbackMessage = "⚠️ Task title cannot be empty.";
            }

            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            ResetInputFields();
            return Page();
        }

        /// <summary>
        /// Deletes a task by its id
        /// </summary>
        /// <param name="id">The unique identifier of the task to delete</param>
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            _logger.LogInformation("Deleting task ID: {Id}", id);
            var response = await _http.DeleteAsync($"api/tasks/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["DeleteMessage"] = "🗑️ Task deleted successfully.";
            }
            else
            {
                TempData["DeleteMessage"] = "⚠️ Could not delete the task.";
            }
            return RedirectToPage();
        }

        /// <summary>
        /// Searches tasks by ID or assignee and displays only matching results.
        /// </summary>
        public async Task<IActionResult> OnPostSearchAsync(string? assignee, int? id)
        {
            _logger.LogInformation("Calling API search: id={Id}, assignee={Assignee}", id, assignee);

            string query = "api/tasks/search";
            if (id.HasValue)
            {
                query += $"?id={id.Value}";
            }
            else if (!string.IsNullOrWhiteSpace(assignee))
            {
                query += $"?assignee={Uri.EscapeDataString(assignee)}";
            }
            else
            {
                //Reload the tasks list
                Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
                return Page();
            }

            try
            {
                var response = await _http.GetAsync(query);

                if (response.IsSuccessStatusCode)
                {
                    SearchResults = await response.Content.ReadFromJsonAsync<List<TaskItem>>() ?? new();
                    _logger.LogInformation("Found {Count} matching tasks", SearchResults.Count);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    SearchResults = new List<TaskItem>();
                    _logger.LogWarning("No matching results from API.");
                }
                else
                {
                    _logger.LogWarning("Unexpected API response: {Status}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API search endpoint.");
                SearchResults = new List<TaskItem>();
            }

            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();

            if (SearchResults == null || SearchResults.Count == 0)
            {
                TempData["SearchMessage"] = "Task not found.";
            }
            else
            {
                TempData.Remove("SearchMessage"); // clear message if found
            }

            return Page();
        }

        /// <summary>
        /// Loads an existing task s info into the Update form by its ID.
        /// </summary>
        public async Task<IActionResult> OnPostLoadUpdateTaskAsync()
        {
            if (!UpdateTaskId.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Enter task ID");
                return Page();
            }

            var resp = await _http.GetAsync($"api/tasks/{UpdateTaskId.Value}");
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                TaskToUpdate = null;
                TempData["UpdateTaskMessage"] = "⚠️ Task not found.";
                return Page();
            }

            resp.EnsureSuccessStatusCode();
            TaskToUpdate = await resp.Content.ReadFromJsonAsync<TaskItem>();

            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            TempData["KeepUpdateOpen"] = true;
            return Page();
        }


        /// <summary>
        /// Saves the updated details title, description, etc. back to the API.
        /// </summary>
        public async Task<IActionResult> OnPostSaveUpdateTaskAsync()
        {
            if (TaskToUpdate != null)
            {
                _logger.LogInformation("Saving changes for task ID {Id}", TaskToUpdate.Id);
                var response = await _http.PutAsJsonAsync($"api/tasks/{TaskToUpdate.Id}", TaskToUpdate);

                if (response.IsSuccessStatusCode)
                {
                    TempData["UpdateTaskMessage"] = "✅ Task updated successfully.";
                }
                else
                {
                    TempData["UpdateTaskMessage"] = "⚠️ Could not update task.";
                    _logger.LogWarning("Failed to update task {Id}. Status: {Status}", TaskToUpdate.Id, response.StatusCode);
                }
            }

            //reset fields and reload list
            TaskToUpdate = null;
            UpdateTaskId = null;
            ModelState.Clear();
            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            return Page();
        }

        /// <summary>
        /// updates the assignee name for a specific task.
        /// </summary>
        public async Task<IActionResult> OnPostUpdateAssigneeAsync(int id, string newAssignee)
        {
            _logger.LogInformation("Updating assignee for task {Id} to {Assignee}", id, newAssignee);

            if (string.IsNullOrWhiteSpace(newAssignee))
            {
                ModelState.AddModelError("", "Assignee name cannot be empty.");
                return Page();
            }

            var task = await _http.GetFromJsonAsync<TaskItem>($"api/tasks/{id}");
            if (task != null)
            {
                task.Assignee = newAssignee;
                var response = await _http.PutAsJsonAsync($"api/tasks/{id}", task);

                if (!response.IsSuccessStatusCode)
                    _logger.LogWarning("Failed to update assignee for task {Id}. Status: {Status}", id, response.StatusCode);
            }

            //reset and reload data
            ResetInputFields();
            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();

            if (task != null)
            {
                task.Assignee = newAssignee;
                var response = await _http.PutAsJsonAsync($"api/tasks/{id}", task);

                if (response.IsSuccessStatusCode)
                    TempData["AssigneeMessage"] = "✅ Assignee updated successfully.";
                else
                    TempData["AssigneeMessage"] = "⚠️ could not update assignee.";
            }

            return Page();
        }

        /// <summary>
        /// Removes the assignee for a specific task.sets it to null or empty
        /// </summary>
        public async Task<IActionResult> OnPostRemoveAssigneeAsync(int id)
        {
            _logger.LogInformation("Removing assignee for task {Id}", id);

            var task = await _http.GetFromJsonAsync<TaskItem>($"api/tasks/{id}");
            if (task != null)
            {
                task.Assignee = null; 
                var response = await _http.PutAsJsonAsync($"api/tasks/{id}", task);

                if (!response.IsSuccessStatusCode)
                    _logger.LogWarning("Failed to remove assignee for task {Id}. Status: {Status}", id, response.StatusCode);
            }

            //Reset and reload
            ResetInputFields();
            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            return Page();
        }

        /// <summary>
        /// Updates the priority Low, Medium, High for a task.
        /// </summary>
        public async Task<IActionResult> OnPostUpdatePriorityAsync(int id, string newPriority)
        {
            _logger.LogInformation("Updating priority for task {Id} to {Priority}", id, newPriority);

            var task = await _http.GetFromJsonAsync<TaskItem>($"api/tasks/{id}");
            if (task != null)
            {
                task.Priority = string.IsNullOrWhiteSpace(newPriority) ? null : newPriority;
                var response = await _http.PutAsJsonAsync($"api/tasks/{id}", task);

                if (!response.IsSuccessStatusCode)
                    _logger.LogWarning("Failed to update priority for task {Id}. Status: {Status}", id, response.StatusCode);
            }

            ResetInputFields();
            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            if (task != null)
            {
                task.Priority = newPriority;
                var response = await _http.PutAsJsonAsync($"api/tasks/{id}", task);

                if (response.IsSuccessStatusCode)
                    TempData["PriorityMessage"] = "✅ Priority updated successfully.";
                else
                    TempData["PriorityMessage"] = "⚠️ could not update Priority.";
            }
            return Page();
        }

        /// <summary>
        /// Removes the priority value from a task.
        /// </summary>
        public async Task<IActionResult> OnPostRemovePriorityAsync(int id)
        {
            _logger.LogInformation("Removing priority for task {Id}", id);

            var task = await _http.GetFromJsonAsync<TaskItem>($"api/tasks/{id}");
            if (task != null)
            {
                task.Priority = null;
                var response = await _http.PutAsJsonAsync($"api/tasks/{id}", task);

                if (!response.IsSuccessStatusCode)
                    _logger.LogWarning("Failed to remove priority for task {Id}. Status: {Status}", id, response.StatusCode);
            }

            ResetInputFields();
            Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new();
            return Page();
        }

        /// <summary>
        /// Clears all input fields to prevent old values staying after postback.
        /// </summary>
        private void ResetInputFields()
        {
            NewTaskTitle = null;
            NewDescription = null;
            NewAssignee = null;
            NewPriority = null;
            NewIsCompleted = false;
            ModelState.Clear();
        }
    }
}
