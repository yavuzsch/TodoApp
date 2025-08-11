using MediatR;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Commands
{
    public class CreateTodoCommand : IRequest<TodoDto>
    {
        public string Title { get; set; }
        public string? Description { get; set; }
    }
}