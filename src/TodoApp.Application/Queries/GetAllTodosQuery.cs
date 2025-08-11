using System.Collections.Generic;
using MediatR;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Queries
{
    public class GetAllTodosQuery : IRequest<IEnumerable<TodoDto>>
    {
    }
}