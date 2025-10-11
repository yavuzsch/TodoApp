using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoApp.WebMvc.Models;
using TodoApp.WebMvc.Services;

namespace TodoApp.WebMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITodoApiClient _todoApi;

        public HomeController(ITodoApiClient todoApi)
        {
            _todoApi = todoApi;
        }

        // GET: /Home/Index
        public async Task<IActionResult> Index()
        {
            var todos = await _todoApi.GetAllAsync();
            return View(todos);
        }

        // GET: /Home/Create
        public IActionResult Create()
        {
            return View(new TodoViewModel());
        }

        // POST: /Home/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _todoApi.CreateAsync(model.Title, model.Description);
            if (result == null)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the todo item.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Home/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var todo = await _todoApi.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: /Home/EditDetails/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDetails(Guid id, TodoViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            var success = await _todoApi.EditDetailsAsync(id, model.Title, model.Description);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the todo item.");
                return View("Edit", model);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Home/SetCompletion/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetCompletion(Guid id, bool isCompleted)
        {
            var success = await _todoApi.SetCompletionAsync(id, isCompleted);
            if (!success)
            {
                TempData["Error"] = "An error occurred while updating the completion status.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Home/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _todoApi.DeleteAsync(id);
            if (!success)
            {
                TempData["Error"] = "An error occurred while deleting the todo item.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}