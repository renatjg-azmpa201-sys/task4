using BahruzzPractice.Models;

namespace BahruzzPractice.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<Blog>> GetAllAsync();
    }
}
