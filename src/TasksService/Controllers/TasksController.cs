using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace TasksService.Controllers
{
    [Route("api/[controller]")]
    public class TasksController : Controller
    {
        private readonly ITasksRepository _tasksRepository;

        public TasksController(ITasksRepository tasksRepository)
        {
            _tasksRepository = tasksRepository;
        }

        /// <summary>
        /// Get all active tasks
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _tasksRepository.GetAllTasks();
            return Ok(tasks);
        }
        
        /// <summary>
        /// Get task by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("Task id cannot be empty.");
            }

            var task = await _tasksRepository.GetTaskById(id);
            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        /// <summary>
        /// Create new tasks
        /// </summary>
        /// <param name="value"></param>
        /// <returns>The task id</returns>
        [HttpPost]
        public async Task<IActionResult> CreateNewTask([FromBody]Todo value)
        {
            if (value == null)
            {
                return BadRequest("Request body cannot be null.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newTaskId = await _tasksRepository.CreateNewTask(value);
            return CreatedAtAction(nameof(GetTask), new { id = newTaskId }, new { id = newTaskId });
        }
    }
}
