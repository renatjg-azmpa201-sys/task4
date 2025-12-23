using BahruzzPractice.Services.Interfaces;
using BahruzzPractice.ViewModels.Blogs;
using Microsoft.AspNetCore.Mvc;

namespace BahruzzPractice.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }
        public async Task<IActionResult> Index()
        {
            var blogs = await _blogService.GetAllAsync();

            BlogUIVM uIVM = new BlogUIVM()
            {
                Blogs = blogs
            };
            return View(uIVM);
        }
    }
}
