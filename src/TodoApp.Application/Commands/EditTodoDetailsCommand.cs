using System;
using MediatR;

namespace TodoApp.Application.Commands
{
    public class EditTodoDetailsCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
    }
}