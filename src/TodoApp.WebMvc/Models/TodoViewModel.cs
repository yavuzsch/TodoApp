using System;
using System.ComponentModel.DataAnnotations;

namespace TodoApp.WebMvc.Models
{
    public class TodoViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title can not be longer than 100 characters.")]
        public string Title { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Description can not be longer than 500 characters.")]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        [DataType(DataType.Date)]
        public DateTime CreatedAt { get; set; }

        [DataType(DataType.Date)]
        public DateTime? UpdatedAt { get; set; }
    }
}