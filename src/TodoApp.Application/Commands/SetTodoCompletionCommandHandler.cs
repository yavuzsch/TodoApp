using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TodoApp.Domain.Entities;
using TodoApp.Domain.ValueObjects;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Commands
{
    public class SetTodoCompletionCommandHandler : IRequestHandler<SetTodoCompletionCommand, bool>
    {
        private readonly ITodoRepository _todoRepository;

        public SetTodoCompletionCommandHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<bool> Handle(SetTodoCompletionCommand request, CancellationToken cancellationToken)
        {
            var todo = await _todoRepository.GetByIdAsync(request.Id);
            if (todo == null)
                return false;

            if (todo.IsCompleted != request.IsCompleted)
            {
                if (request.IsCompleted)
                    todo.MarkAsCompleted();
                else
                    todo.MarkAsUncompleted();

                await _todoRepository.UpdateAsync(todo);
            }

            return true;
        }
    }
}