using BahruzzPractice.Models;

namespace BahruzzPractice.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task<SliderInfo> GetAllAsync();
    }
}
