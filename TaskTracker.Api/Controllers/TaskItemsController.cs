using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Models;
using TaskTracker.Services;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TaskItemsController : ControllerBase
    {
        private readonly ITaskRepository _repo;

        public TaskItemsController(ITaskRepository repo)
        {
            _repo = repo;
        }

        // GET api/tasks
        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _repo.GetAll();
            return Ok(items); // 200
        }

        // GET api/tasks/5
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var item = _repo.GetById(id);
            if (item == null) return NotFound(); // 404
            return Ok(item); // 200
        }

        // GET api/tasks/search?assignee=alice
        [HttpGet("search")]
        public IActionResult SearchByAssignee([FromQuery] string assignee)
        {
            if (string.IsNullOrWhiteSpace(assignee)) return BadRequest("assignee is required."); // 400
            var items = _repo.GetAll().Where(t => string.Equals(t.Assignee, assignee, StringComparison.OrdinalIgnoreCase));
            return Ok(items); // 200
        }

        // POST api/tasks
        [HttpPost]
        public IActionResult Create([FromBody] TaskItem input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.Title))
                return BadRequest("Title is required."); // 400

            var toCreate = new TaskItem
            {
                Title = input.Title,
                Description = input.Description ?? string.Empty,
                Assignee = input.Assignee,
                Priority = input.Priority,
                IsCompleted = input.IsCompleted
            };

            _repo.Add(toCreate);
            return CreatedAtAction(nameof(GetById), new { id = toCreate.Id }, toCreate); // 201
        }

        // PUT api/tasks/5
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] TaskItem input)
        {
            if (input == null || id != input.Id) return BadRequest("Id mismatch."); // 400
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound(); // 404

            _repo.Update(input);
            return NoContent(); // 204
        }

        // DELETE api/tasks/5
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound(); // 404
            _repo.Delete(id);
            return NoContent(); // 204
        }

        // PUT api/tasks/5/assignee
        [HttpPut("{id:int}/assignee")]
        public IActionResult SetAssignee(int id, [FromBody] AssigneeRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Assignee))
                return BadRequest("Assignee is required."); // 400

            var existing = _repo.GetById(id);
            if (existing == null) return NotFound(); // 404

            existing.Assignee = req.Assignee;
            _repo.Update(existing);
            return Ok(existing); // 200
        }

        // DELETE api/tasks/5/assignee
        [HttpDelete("{id:int}/assignee")]
        public IActionResult RemoveAssignee(int id)
        {
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound(); // 404

            existing.Assignee = null;
            _repo.Update(existing);
            return NoContent(); // 204
        }

        // PUT api/tasks/5/priority
        [HttpPut("{id:int}/priority")]
        public IActionResult SetPriority(int id, [FromBody] PriorityRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Priority))
                return BadRequest("Priority is required."); // 400

            var existing = _repo.GetById(id);
            if (existing == null) return NotFound(); // 404

            existing.Priority = req.Priority;
            _repo.Update(existing);
            return Ok(existing); // 200
        }

        // DELETE api/tasks/5/priority
        [HttpDelete("{id:int}/priority")]
        public IActionResult RemovePriority(int id)
        {
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound(); // 404

            existing.Priority = null;
            _repo.Update(existing);
            return NoContent(); // 204
        }

        // Update priority — reject "None"
        [HttpPut("{id:int}/priority")]
        public IActionResult UpdatePriority(int id, [FromBody] PriorityRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Priority))
                return BadRequest("Priority is required."); // 400

            if (string.Equals(request.Priority, "None", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Setting priority to 'None' is not allowed. Use the remove endpoint instead."); // 400

            var task = _repo.GetById(id);
            if (task is null) return NotFound(); // 404

            task.Priority = request.Priority.Trim();
            _repo.Update(task);
            return NoContent(); // 204
        }
    }

    public sealed class AssigneeRequest
    {
        public string Assignee { get; set; } = string.Empty;
    }

    public sealed class PriorityRequest
    {
        public string Priority { get; set; } = string.Empty;
    }
}
