using Microsoft.AspNetCore.Mvc;

namespace TaskTracker.Api.Controllers
{
    public class TasksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
