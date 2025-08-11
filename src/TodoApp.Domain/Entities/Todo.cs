using TodoApp.Domain.ValueObjects;

namespace TodoApp.Domain.Entities
{
    public class Todo
    {
        public Guid Id { get; private set; }
        public TodoTitle Title { get; private set; }
        public TodoDescription? Description { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        protected Todo() { }

        public Todo(TodoTitle title, TodoDescription? description)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            IsCompleted = false;
            CreatedAt = DateTime.UtcNow;
        }

        private void SetUpdatedNow()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsCompleted()
        {
            if (!IsCompleted)
            {
                IsCompleted = true;
                SetUpdatedNow();
            }
        }

        public void MarkAsUncompleted()
        {
            if (IsCompleted)
            {
                IsCompleted = false;
                SetUpdatedNow();
            }
        }

        public void EditDetails(TodoTitle newTitle, TodoDescription? newDescription)
        {
            bool titleChanged = !Title.Equals(newTitle);
            bool descriptionChanged = (Description == null && newDescription != null)
                || (Description != null && !Description.Equals(newDescription));

            if (titleChanged || descriptionChanged)
            {
                Title = newTitle;
                Description = newDescription;
                SetUpdatedNow();
            }
        }
    }
}