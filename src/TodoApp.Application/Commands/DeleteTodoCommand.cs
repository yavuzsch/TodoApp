using System;
using MediatR;

namespace TodoApp.Application.Commands
{
    public class DeleteTodoCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
}