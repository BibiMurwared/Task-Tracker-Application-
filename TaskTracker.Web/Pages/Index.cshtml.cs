using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using TaskTracker.Api.Models;

namespace TaskTracker.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly HttpClient _http;

    public List<TaskItem> Tasks { get; set; } = new();
    [BindProperty]
    public string? NewTaskTitle { get; set; }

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
        _logger.LogInformation("Loading tasks from API");
        Tasks = await _http.GetFromJsonAsync<List<TaskItem>>("api/tasks") ?? new List<TaskItem>();
        _logger.LogInformation("Loaded {Count} tasks", Tasks.Count);
    }

    /// <summary>
    /// Handles POST requests to the page. Creates a new task
    /// </summary>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            _logger.LogInformation("Creating new task with title: {Title}", NewTaskTitle);
            await _http.PostAsJsonAsync("api/tasks", new TaskItem { Title = NewTaskTitle });
        }
        return RedirectToPage();
    }
    /// <summary>
    /// Deletes a task by its id
    /// </summary>
    /// <param name="id">The unique identifier of the task to delete</param>
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        _logger.LogInformation("Deleting task with id: {Id}", id);
        await _http.DeleteAsync($"api/tasks/{id}");
        return RedirectToPage();
    }
}
