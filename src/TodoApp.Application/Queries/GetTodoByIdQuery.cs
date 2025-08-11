using System;
using MediatR;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Queries
{
    public class GetTodoByIdQuery : IRequest<TodoDto?>
    {
        public Guid Id { get; set; }

        public GetTodoByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}