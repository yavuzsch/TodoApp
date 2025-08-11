using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TodoApp.Domain.Entities;
using TodoApp.Domain.ValueObjects;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Commands
{
    public class EditTodoDetailsCommandHandler : IRequestHandler<EditTodoDetailsCommand, bool>
    {
        private readonly ITodoRepository _todoRepository;

        public EditTodoDetailsCommandHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<bool> Handle(EditTodoDetailsCommand request, CancellationToken cancellationToken)
        {
            var todo = await _todoRepository.GetByIdAsync(request.Id);
            if (todo == null)
                return false;

            todo.EditDetails(
                new TodoTitle(request.Title),
                new TodoDescription(request.Description)
                );

            await _todoRepository.UpdateAsync(todo);
            return true;
        }
    }
}