using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks = new()
    {
        new TaskItem { Id = 1, Title = "Learn ASP.NET Core", IsDone = false },
        new TaskItem { Id = 2, Title = "Set up Swagger", IsDone = true },
    };

    private static int _nextId = 3;

    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetAll() => Ok(Tasks);

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create(TaskItem newTask)
    {
        newTask.Id = _nextId++;
        Tasks.Add(newTask);
        return CreatedAtAction(nameof(GetById), new { id = newTask.Id }, newTask);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updatedTask)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();

        task.Title = updatedTask.Title;
        task.IsDone = updatedTask.IsDone;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();

        Tasks.Remove(task);
        return NoContent();
    }
}
