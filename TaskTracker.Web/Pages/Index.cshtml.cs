using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TaskTracker.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    public string ServerMessage { get; set; } = string.Empty; //Property accessible in index.cshtml

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }
    /// <summary>
    /// Handles GET requests to the page.
    /// </summary>

    public void OnGet()
    {
        ServerMessage = "Welcome to TaskTracker Web!";
    }
    /// <summary>
    /// Handles POST requests to the page.
    /// </summary>
    /// <param name="userInput">Input submitted by the user from the form</param>
    /// <returns>Redirects back to the page with a server message</returns>
    public IActionResult OnPost(string userInput)
    {
        ServerMessage = $"You submitted: {userInput}";
        _logger.LogInformation("User submitted: {UserInput}", userInput);
        return Page();
    }
    /// <summary>
    /// Handles DELETE requests to the page using a place holder for now
    /// </summary>
    /// <param name="id">ID of the task to delete</param>
    /// <returns>JSON result indicating success</returns>
    public IActionResult OnDelete(int id) {
        //Placeholder for delete logic
        _logger.LogInformation("Delete request for task ID: {Id}", id);
        return new JsonResult(new { success = true, message = $"Task with ID {id} deleted." });
    }
}
