using BahruzzPractice.Data;
using BahruzzPractice.Models;
using BahruzzPractice.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BahruzzPractice.Services
{
    public class SliderService : ISliderService
    { private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Slider>> GetAllAsync()
        {
            List<Slider> sliders = await _context.Sliders.ToListAsync();
            return sliders;
        }
    }
}
