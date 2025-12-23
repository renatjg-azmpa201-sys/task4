using BahruzzPractice.Data;
using BahruzzPractice.Models;
using BahruzzPractice.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BahruzzPractice.Services
{
    public class SliderInfoService : ISliderInfoService
    { private readonly AppDbContext _context;
        public SliderInfoService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<SliderInfo> GetAllAsync()
        {
            var sliderInfo = await _context.SliderInfo.FirstOrDefaultAsync();
            return sliderInfo;
        }
    }
}
