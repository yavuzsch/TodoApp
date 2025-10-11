using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApp.WebMvc.Models;

namespace TodoApp.WebMvc.Services
{
    public interface ITodoApiClient
    {
        Task<IEnumerable<TodoViewModel>> GetAllAsync();
        Task<TodoViewModel?> GetByIdAsync(Guid id);
        Task<TodoViewModel?> CreateAsync(string title, string? description);
        Task<bool> EditDetailsAsync(Guid id, string title, string? description);
        Task<bool> SetCompletionAsync(Guid id, bool isCompleted);
        Task<bool> DeleteAsync(Guid id);
    }
}