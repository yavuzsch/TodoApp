using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TodoApp.WebMvc.Models;

namespace TodoApp.WebMvc.Services
{
    public class TodoApiClient : ITodoApiClient
    {
        private readonly HttpClient _http;

        public TodoApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<IEnumerable<TodoViewModel>> GetAllAsync()
        {
            var todos = await _http.GetFromJsonAsync<IEnumerable<TodoViewModel>>("api/todo");
            return todos ?? Array.Empty<TodoViewModel>();
        }

        public async Task<TodoViewModel?> GetByIdAsync(Guid id)
        {
            var response = await _http.GetAsync($"api/todo/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TodoViewModel>();
        }

        public async Task<TodoViewModel?> CreateAsync(string title, string? description)
        {
            var response = await _http.PostAsJsonAsync("api/todo", new
            {
                Title = title,
                Description = description
            });

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<TodoViewModel>();
        }

        public async Task<bool> EditDetailsAsync(Guid id, string title, string? description)
        {
            var response = await _http.PutAsJsonAsync($"api/todo/{id}/details", new
            {
                Id = id,
                Title = title,
                Description = description
            });

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SetCompletionAsync(Guid id, bool isCompleted)
        {
            var response = await _http.PutAsJsonAsync($"api/todo/{id}/completion", new
            {
                Id = id,
                IsCompleted = isCompleted
            });

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var response = await _http.DeleteAsync($"api/todo/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}