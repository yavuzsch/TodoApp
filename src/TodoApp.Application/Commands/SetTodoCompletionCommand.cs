using System;
using MediatR;

namespace TodoApp.Application.Commands
{
    public class SetTodoCompletionCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public bool IsCompleted { get; set; }
    }
}