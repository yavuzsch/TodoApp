using Microsoft.AspNetCore.Mvc;
using MediatR;
using TodoApp.Application.Commands;
using TodoApp.Application.Queries;

namespace TodoApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TodoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllTodosQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetTodoByIdQuery(id));
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoCommand command)
        {
            var created = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}/details")]
        public async Task<IActionResult> EditDetails(Guid id, EditTodoDetailsCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("Todo ID mismatch.");
            }
            var updated = await _mediator.Send(command);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("{id}/completion")]
        public async Task<IActionResult> SetCompletion(Guid id, SetTodoCompletionCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("Todo ID mismatch.");
            }
            var updated = await _mediator.Send(command);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _mediator.Send(new DeleteTodoCommand { Id = id });
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}