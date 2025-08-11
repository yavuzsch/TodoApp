using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Commands
{
    public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, bool>
    {
        private readonly ITodoRepository _todoRepository;

        public DeleteTodoCommandHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = await _todoRepository.GetByIdAsync(request.Id);
            if (todo == null)
                return false;

            await _todoRepository.DeleteAsync(request.Id);
            return true;
        }
    }
}