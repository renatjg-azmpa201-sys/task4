using BahruzzPractice.Models;

namespace BahruzzPractice.ViewModels
{
    public class HomeVm
    {

        public IEnumerable<Slider> Sliders { get; set; }
        public SliderInfo SliderInfo { get; set; }
        public IEnumerable<Blog> Blogs { get; set; }


    }
}
