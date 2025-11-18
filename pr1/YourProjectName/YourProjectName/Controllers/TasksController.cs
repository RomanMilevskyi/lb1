using Microsoft.AspNetCore.Mvc;
using TaskManager.Application;
using TaskManager.Domain;
using TaskManager.Controllers.Requests;

namespace TaskManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _service;

    public TaskController(ITaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpPost]
    public IActionResult Create(CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            UserId = request.UserId
        };

        _service.Add(task);

        return Ok(task);
    }
}
