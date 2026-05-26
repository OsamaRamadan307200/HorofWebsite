namespace WebApplication1.ViewModel
{
    public class SlideViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string TypeClassName { get; set; }
        public object Content { get; set; } // Parsed JSON content
        public string PartialViewName => $"_SlideTypes/_{TypeClassName}";
        public int position { get; set; }
    }
}
