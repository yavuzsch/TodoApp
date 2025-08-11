using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TodoApp.Domain.Repositories;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Queries
{
    public class GetAllTodosQueryHandler : IRequestHandler<GetAllTodosQuery, IEnumerable<TodoDto>>
    {
        private readonly ITodoRepository _todoRepository;

        public GetAllTodosQueryHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<IEnumerable<TodoDto>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
        {
            var todos = await _todoRepository.GetAllAsync();

            var dtos = new List<TodoDto>();
            foreach (var todo in todos)
            {
                dtos.Add(new TodoDto
                {
                    Id = todo.Id,
                    Title = todo.Title.Value,
                    Description = todo.Description?.Value,
                    IsCompleted = todo.IsCompleted,
                    CreatedAt = todo.CreatedAt,
                    UpdatedAt = todo.UpdatedAt
                });
            }

            return dtos;
        }
    }
}