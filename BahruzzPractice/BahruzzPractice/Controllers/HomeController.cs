using BahruzzPractice.Data;
using BahruzzPractice.Models;
using BahruzzPractice.Services.Interfaces;
using BahruzzPractice.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BahruzzPractice.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        private readonly IBlogService _blogService;
        private readonly ISliderInfoService _sliderInfoService;
        private readonly ISliderService _sliderService;



        public HomeController(
            AppDbContext context,
            IBlogService blogService,
            ISliderInfoService sliderInfoService,
            ISliderService sliderService
            )
        {
            _context = context;
            _blogService = blogService;
            _sliderInfoService = sliderInfoService;
            _sliderService = sliderService;
        }

        public async Task<IActionResult> Index()
        {
            SliderInfo sliderInfo = await _sliderInfoService.GetAllAsync();
            var blogs = await _blogService.GetAllAsync();
            var sliders = await _sliderService.GetAllAsync();

            HomeVm model = new HomeVm()
            {
                Sliders = sliders,
                SliderInfo = sliderInfo,
                Blogs = blogs
            };

            return View(model);
        }
    }
}