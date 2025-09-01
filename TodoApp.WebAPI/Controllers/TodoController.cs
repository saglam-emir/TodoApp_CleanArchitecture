using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.DTOs.Todo;
using TodoApp.Application.Services.Interfaces;
using TodoApp.Domain.Enums;

namespace TodoApp.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // GET: api/todo
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<TodoDto>>> GetAll() 
        {
            var todos = await _todoService.GetAllAsync();
            return Ok(todos);
        }

        // GET: api/todo/{id}
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TodoDto>> GetById(Guid id)
        {
            var todo = await _todoService.GetByIdAsync(id);
            
            if (todo == null)
                return NotFound();

            return Ok(todo);
        }

        // GET: api/todo/status/{status}
        [HttpGet("status/{status}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<TodoDto>>> GetByStatus(TodoStatus status)
        {
            var todos = await _todoService.GetByStatusAsync(status);

            if (todos == null)
                return NotFound();
            return Ok(todos);
        }

        // POST: api/todo
        [HttpPost]
        [Authorize(Roles = "Standart")]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateTodoRequest request) 
        {
            var id = await _todoService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        // PUT: api/todo/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Standart")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateTodoRequest request) 
        {
            if (id != request.Id)
                return BadRequest("Id in URL and body must match.");

            var updated = await _todoService.UpdateAsync(request);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/todo/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin,Standart")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var deleted = await _todoService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
