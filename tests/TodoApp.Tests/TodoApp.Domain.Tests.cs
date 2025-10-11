using System;
using Xunit;
using TodoApp.Domain.Entities;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Domain.Tests
{
    public class TodoAppDomainTests
    {
        [Fact]
        public void NewTodo_ShouldHaveDefaultValues()
        {
            // Arrange
            var title = new TodoTitle("Title");
            var description = new TodoDescription("Description");

            // Act
            var todo = new Todo(title, description);

            // Assert
            Assert.False(todo.IsCompleted);
            Assert.Equal(todo.Title, title);
            Assert.Equal(todo.Description, description);
            Assert.NotEqual(Guid.Empty, todo.Id);
            Assert.True(todo.CreatedAt <= DateTime.UtcNow);
            Assert.Null(todo.UpdatedAt);
        }

        [Fact]
        public void TodoTitle_ShouldThrowException_WhenEmpty()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new TodoTitle(""));
        }

        [Fact]
        public void Todo_ShouldUpdate_UpdatedAt_WhenDetailsAreEdited()
        {
            // Arrange
            var title = new TodoTitle("Title");
            var description = new TodoDescription("Description");
            var todo = new Todo(title, description);

            // Act
            todo.EditDetails(new TodoTitle("Edited Title"), new TodoDescription("Edited Description"));
            var updatedAtAfterEdit = todo.UpdatedAt;

            // Assert
            Assert.Equal("Edited Title", todo.Title.Value);
            Assert.Equal("Edited Description", todo.Description!.Value);
            Assert.NotNull(updatedAtAfterEdit);
        }

        [Fact]
        public void Todo_MarkAsCompleted_ShouldSetIsCompletedTrue_AndUpdateUpdatedAt()
        {
            // Arrange
            var todo = new Todo(new TodoTitle("Title"), new TodoDescription("Description"));

            // Act
            todo.MarkAsCompleted();

            // Assert
            Assert.True(todo.IsCompleted);
            Assert.NotNull(todo.UpdatedAt);
        }

        [Fact]
        public void Todo_MarkAsUncompleted_ShouldSetIsCompletedFalse_AndUpdateUpdatedAt()
        {
            // Arrange
            var todo = new Todo(new TodoTitle("Title"), new TodoDescription("Description"));
            todo.MarkAsCompleted();
            var updatedAtAfterComplete = todo.UpdatedAt;

            // Act
            System.Threading.Thread.Sleep(10);
            todo.MarkAsUncompleted();
            var updatedAtAfterUncomplete = todo.UpdatedAt;

            // Assert
            Assert.False(todo.IsCompleted);
            Assert.NotNull(updatedAtAfterUncomplete);
            Assert.True(updatedAtAfterComplete < updatedAtAfterUncomplete);
        }
    }
}