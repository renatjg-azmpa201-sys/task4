using BahruzzPractice.Models;

namespace BahruzzPractice.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<Slider>> GetAllAsync();
    }
}
