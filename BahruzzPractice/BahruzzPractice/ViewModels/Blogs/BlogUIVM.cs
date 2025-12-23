namespace BahruzzPractice.ViewModels.Blogs
{
    public class BlogUIVM : HomeVm
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> Image { get; set; }
    }
}
