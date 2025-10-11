using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using TodoApp.Domain.Entities;
using TodoApp.Domain.ValueObjects;
using TodoApp.Domain.Repositories;
using TodoApp.Application.Commands;
using TodoApp.Application.Queries;

namespace TodoApp.Application.Tests
{
    public class TodoAppApplicationTests
    {
        private readonly Mock<ITodoRepository> _mockRepo;
        private readonly Guid _todoId;
        private readonly Todo _todo;

        public TodoAppApplicationTests()
        {
            _todoId = Guid.NewGuid();
            _todo = new Todo(new TodoTitle("Title"), new TodoDescription("Description"));

            _mockRepo = new Mock<ITodoRepository>();
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(_todo);
            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Todo>())).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Todo>())).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.DeleteAsync(It.IsAny<Guid>())).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Todo> { _todo });
        }

        [Fact]
        public async Task CreateTodoCommandHandler_Should_Call_AddAsync()
        {
            // Arrange
            var handler = new CreateTodoCommandHandler(_mockRepo.Object);
            var command = new CreateTodoCommand { Title = "Title", Description = "Description" };

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Todo>()), Times.Once);
        }

        [Fact]
        public async Task DeleteTodoCommandHandler_Should_Call_DeleteAsync()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(_todoId)).ReturnsAsync(_todo);

            var handler = new DeleteTodoCommandHandler(_mockRepo.Object);
            var command = new DeleteTodoCommand { Id = _todoId };

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Once);
        }

        [Fact]
        public async Task EditTodoDetailsCommandHandler_Should_Call_UpdateAsync()
        {
            // Arrange
            var handler = new EditTodoDetailsCommandHandler(_mockRepo.Object);
            var command = new EditTodoDetailsCommand
            {
                Id = _todoId,
                Title = "Edited Title",
                Description = "Edited Description"
            };

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Todo>()), Times.Once);
        }

        [Fact]
        public async Task SetTodoCompletionCommandHandler_Should_Call_UpdateAsync()
        {
            // Arrange
            var handler = new SetTodoCompletionCommandHandler(_mockRepo.Object);
            var command = new SetTodoCompletionCommand { Id = _todoId, IsCompleted = true };

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Todo>()), Times.Once);
        }

        [Fact]
        public async Task GetAllTodosQueryHandler_Should_Call_GetAllAsync()
        {
            // Arrange
            var handler = new GetAllTodosQueryHandler(_mockRepo.Object);

            // Act
            var result = await handler.Handle(new GetAllTodosQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTodoByIdQueryHandler_Should_Call_GetByIdAsync()
        {
            // Arrange
            var handler = new GetTodoByIdQueryHandler(_mockRepo.Object);

            // Act
            var result = await handler.Handle(new GetTodoByIdQuery(_todoId), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            _mockRepo.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
        }

        [Fact]
        public async Task Handlers_Should_ReturnFalseOrNull_WhenTodoDoesNotExist()
        {
            // Arrange
            var repo = new Mock<ITodoRepository>();
            repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Todo?)null);
            var id = Guid.NewGuid();

            // Act & Assert
            var deleteHandler = new DeleteTodoCommandHandler(repo.Object);
            var deleteResult = await deleteHandler.Handle(new DeleteTodoCommand { Id = id }, CancellationToken.None);
            Assert.False(deleteResult);

            var editHandler = new EditTodoDetailsCommandHandler(repo.Object);
            var editResult = await editHandler.Handle(new EditTodoDetailsCommand { Id = id, Title = "X", Description = "Y" }, CancellationToken.None);
            Assert.False(editResult);

            var setHandler = new SetTodoCompletionCommandHandler(repo.Object);
            var setResult = await setHandler.Handle(new SetTodoCompletionCommand { Id = id, IsCompleted = true }, CancellationToken.None);
            Assert.False(setResult);

            var getByIdHandler = new GetTodoByIdQueryHandler(repo.Object);
            var getResult = await getByIdHandler.Handle(new GetTodoByIdQuery(id), CancellationToken.None);
            Assert.Null(getResult);
        }
    }
}