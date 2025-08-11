using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TodoApp.Domain.Entities;
using TodoApp.Domain.ValueObjects;
using TodoApp.Domain.Repositories;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Commands
{
    public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoDto>
    {
        private readonly ITodoRepository _todoRepository;

        public CreateTodoCommandHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<TodoDto> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = new Todo(
                new TodoTitle(request.Title),
                new TodoDescription(request.Description)
            );

            await _todoRepository.AddAsync(todo);

            return new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title.Value,
                Description = todo.Description?.Value,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt
            };
        }
    }
}