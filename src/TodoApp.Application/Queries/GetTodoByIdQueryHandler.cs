using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TodoApp.Domain.Repositories;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Queries
{
    public class GetTodoByIdQueryHandler : IRequestHandler<GetTodoByIdQuery, TodoDto?>
    {
        private readonly ITodoRepository _todoRepository;

        public GetTodoByIdQueryHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<TodoDto?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
        {
            var todo = await _todoRepository.GetByIdAsync(request.Id);
            if (todo == null)
                return null;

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