namespace WebApplication1.ViewModel
{
    public class SlideAnswerModel
    {
        public bool? Check { get; set; } = null;
        public int lessonId {  get; set; }
        public int? points { get; set; }
        public string ClassName { get; set; }
        public string? Answer { get; set; }
        public int Position { get; set; }
    }
}
