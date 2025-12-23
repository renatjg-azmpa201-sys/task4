using BahruzzPractice.Data;
using BahruzzPractice.Models;
using BahruzzPractice.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BahruzzPractice.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;

        public BlogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Blog>> GetAllAsync()
        {
            return await _context.Blogs.Include(b => b.Images)
        .ToListAsync();
        }
    }
}

