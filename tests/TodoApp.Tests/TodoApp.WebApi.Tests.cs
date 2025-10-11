using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using TodoApp.Application.Commands;
using TodoApp.Application.DTOs;
using TodoApp.Application.Queries;
using TodoApp.WebApi.Controllers;

namespace TodoApp.WebApi.Tests
{
    public class TodoControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly TodoController _controller;

        public TodoControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new TodoController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkWithTodos()
        {
            var todos = new List<TodoDto> { new() { Id = Guid.NewGuid(), Title = "Title" } };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllTodosQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(todos);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(todos, okResult.Value);
        }

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenTodoExists()
        {
            var todo = new TodoDto { Id = Guid.NewGuid(), Title = "Title" };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetTodoByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(todo);

            var result = await _controller.GetById(todo.Id);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(todo, okResult.Value);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenTodoDoesNotExist()
        {
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetTodoByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((TodoDto?)null);

            var result = await _controller.GetById(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction()
        {
            var createdTodo = new TodoDto { Id = Guid.NewGuid(), Title = "Title" };
            var command = new CreateTodoCommand { Title = "Title", Description = "Description" };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdTodo);

            var result = await _controller.Create(command);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(createdTodo, createdResult.Value);
        }

        [Fact]
        public async Task EditDetails_ShouldReturnNoContent_WhenUpdated()
        {
            var id = Guid.NewGuid();
            var command = new EditTodoDetailsCommand { Id = id, Title = "Edited Title", Description = "Edited Description" };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _controller.EditDetails(id, command);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task EditDetails_ShouldReturnBadRequest_WhenIdMismatch()
        {
            var id = Guid.NewGuid();
            var command = new EditTodoDetailsCommand { Id = Guid.NewGuid(), Title = "Edited Title", Description = "Edited Description" };

            var result = await _controller.EditDetails(id, command);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Todo ID mismatch.", badRequest.Value);
        }

        [Fact]
        public async Task EditDetails_ShouldReturnNotFound_WhenTodoDoesNotExist()
        {
            var id = Guid.NewGuid();
            var command = new EditTodoDetailsCommand { Id = id, Title = "Edited Title", Description = "Edited Description" };

            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _controller.EditDetails(id, command);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenDeleted()
        {
            var id = Guid.NewGuid();

            _mediatorMock
                .Setup(m => m.Send(It.Is<DeleteTodoCommand>(c => c.Id == id), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _controller.Delete(id);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNotFound_WhenTodoDoesNotExist()
        {
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<DeleteTodoCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _controller.Delete(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }
    }
}