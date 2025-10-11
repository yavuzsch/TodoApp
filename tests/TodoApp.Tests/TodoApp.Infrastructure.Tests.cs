using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using TodoApp.Domain.Entities;
using TodoApp.Domain.ValueObjects;
using TodoApp.Infrastructure.DbContext;
using TodoApp.Infrastructure.Repositories;

namespace TodoApp.Infrastructure.Tests
{
    public class TodoRepositoryIntegrationTests
    {
        private TodoAppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<TodoAppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new TodoAppDbContext(options);
        }

        [Fact]
        public async Task AddAndGetTodo_ShouldWorkCorrectly()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var repository = new EfCoreTodoRepository(context);

            var todo = new Todo(new TodoTitle("Title"), new TodoDescription("Description"));

            // Act
            await repository.AddAsync(todo);
            var fetched = await repository.GetByIdAsync(todo.Id);

            // Assert
            Assert.NotNull(fetched);
            Assert.Equal("Title", fetched!.Title.Value);
            Assert.Equal("Description", fetched.Description!.Value);
        }

        [Fact]
        public async Task UpdateTodo_ShouldPersistChanges()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var repository = new EfCoreTodoRepository(context);

            var todo = new Todo(new TodoTitle("Title"), new TodoDescription("Description"));
            await repository.AddAsync(todo);

            // Act
            todo.EditDetails(new TodoTitle("Edited Title"), new TodoDescription("Edited Description"));
            await repository.UpdateAsync(todo);
            var fetched = await repository.GetByIdAsync(todo.Id);

            // Assert
            Assert.Equal("Edited Title", fetched!.Title.Value);
            Assert.Equal("Edited Description", fetched.Description!.Value);
        }

        [Fact]
        public async Task DeleteTodo_ShouldRemoveTodo()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var repository = new EfCoreTodoRepository(context);

            var todo = new Todo(new TodoTitle("Title"), new TodoDescription("Description"));
            await repository.AddAsync(todo);

            // Act
            await repository.DeleteAsync(todo.Id);
            var fetched = await repository.GetByIdAsync(todo.Id);

            // Assert
            Assert.Null(fetched);
        }

        [Fact]
        public async Task GetAllTodos_ShouldReturnAllAddedTodos()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var repository = new EfCoreTodoRepository(context);

            var todo1 = new Todo(new TodoTitle("T1"), new TodoDescription("D1"));
            var todo2 = new Todo(new TodoTitle("T2"), new TodoDescription("D2"));

            await repository.AddAsync(todo1);
            await repository.AddAsync(todo2);

            // Act
            var allTodos = (await repository.GetAllAsync()).ToList();

            // Assert
            Assert.Equal(2, allTodos.Count);
            Assert.Contains(allTodos, t => t.Title.Value == "T1");
            Assert.Contains(allTodos, t => t.Title.Value == "T2");
        }
    }
}