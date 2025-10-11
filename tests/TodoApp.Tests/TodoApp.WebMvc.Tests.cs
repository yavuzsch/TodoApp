using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Xunit;
using TodoApp.WebMvc.Controllers;
using TodoApp.WebMvc.Models;
using TodoApp.WebMvc.Services;

namespace TodoApp.WebMvc.Tests
{
    public class HomeControllerTests
    {
        private readonly Mock<ITodoApiClient> _mockApi;
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _mockApi = new Mock<ITodoApiClient>();
            _controller = new HomeController(_mockApi.Object);

            _controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(),
                Mock.Of<ITempDataProvider>()
            );
        }

        // Index
        [Fact]
        public async Task Index_ShouldReturnViewWithTodos()
        {
            var todos = new List<TodoViewModel> { new TodoViewModel { Id = Guid.NewGuid(), Title = "Title" } };
            _mockApi.Setup(api => api.GetAllAsync()).ReturnsAsync(todos);

            var result = await _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(todos, viewResult.Model);
        }

        // Create GET
        [Fact]
        public void Create_Get_ShouldReturnViewWithEmptyModel()
        {
            var result = _controller.Create();
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<TodoViewModel>(viewResult.Model);
        }

        // Create POST
        [Fact]
        public async Task Create_Post_InvalidModel_ShouldReturnView()
        {
            _controller.ModelState.AddModelError("Title", "Required");
            var model = new TodoViewModel();

            var result = await _controller.Create(model);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(model, viewResult.Model);
        }

        [Fact]
        public async Task Create_Post_ValidModel_ShouldRedirectToIndex()
        {
            var model = new TodoViewModel { Title = "Title", Description = "Description" };
            _mockApi.Setup(api => api.CreateAsync(model.Title, model.Description)).ReturnsAsync(model);

            var result = await _controller.Create(model);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        // Edit GET
        [Fact]
        public async Task Edit_Get_TodoExists_ShouldReturnView()
        {
            var id = Guid.NewGuid();
            var model = new TodoViewModel { Id = id, Title = "Title" };
            _mockApi.Setup(api => api.GetByIdAsync(id)).ReturnsAsync(model);

            var result = await _controller.Edit(id);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(model, viewResult.Model);
        }

        [Fact]
        public async Task Edit_Get_TodoNotFound_ShouldReturnNotFound()
        {
            var id = Guid.NewGuid();
            _mockApi.Setup(api => api.GetByIdAsync(id)).ReturnsAsync((TodoViewModel?)null);

            var result = await _controller.Edit(id);

            Assert.IsType<NotFoundResult>(result);
        }

        // EditDetails POST
        [Fact]
        public async Task EditDetails_Post_IdMismatch_ShouldReturnBadRequest()
        {
            var model = new TodoViewModel { Id = Guid.NewGuid() };
            var wrongId = Guid.NewGuid();

            var result = await _controller.EditDetails(wrongId, model);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task EditDetails_Post_InvalidModel_ShouldReturnView()
        {
            var id = Guid.NewGuid();
            var model = new TodoViewModel { Id = id };
            _controller.ModelState.AddModelError("Title", "Required");

            var result = await _controller.EditDetails(id, model);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Edit", viewResult.ViewName);
            Assert.Equal(model, viewResult.Model);
        }

        [Fact]
        public async Task EditDetails_Post_Success_ShouldRedirectToIndex()
        {
            var id = Guid.NewGuid();
            var model = new TodoViewModel { Id = id };
            _mockApi.Setup(api => api.EditDetailsAsync(id, model.Title, model.Description)).ReturnsAsync(true);

            var result = await _controller.EditDetails(id, model);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task EditDetails_Post_Failure_ShouldReturnView()
        {
            var id = Guid.NewGuid();
            var model = new TodoViewModel { Id = id };
            _mockApi.Setup(api => api.EditDetailsAsync(id, model.Title, model.Description)).ReturnsAsync(false);

            var result = await _controller.EditDetails(id, model);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Edit", viewResult.ViewName);
            Assert.Equal(model, viewResult.Model);
        }

        // SetCompletion POST
        [Fact]
        public async Task SetCompletion_Success_ShouldRedirectToIndex()
        {
            var id = Guid.NewGuid();
            _mockApi.Setup(api => api.SetCompletionAsync(id, true)).ReturnsAsync(true);

            var result = await _controller.SetCompletion(id, true);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task SetCompletion_Failure_ShouldRedirectToIndexAndSetTempData()
        {
            var id = Guid.NewGuid();
            _mockApi.Setup(api => api.SetCompletionAsync(id, true)).ReturnsAsync(false);

            var result = await _controller.SetCompletion(id, true);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("An error occurred while updating the completion status.", _controller.TempData["Error"]);
        }

        // Delete POST
        [Fact]
        public async Task Delete_Success_ShouldRedirectToIndex()
        {
            var id = Guid.NewGuid();
            _mockApi.Setup(api => api.DeleteAsync(id)).ReturnsAsync(true);

            var result = await _controller.Delete(id);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task Delete_Failure_ShouldRedirectToIndexAndSetTempData()
        {
            var id = Guid.NewGuid();
            _mockApi.Setup(api => api.DeleteAsync(id)).ReturnsAsync(false);

            var result = await _controller.Delete(id);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("An error occurred while deleting the todo item.", _controller.TempData["Error"]);
        }
    }
}