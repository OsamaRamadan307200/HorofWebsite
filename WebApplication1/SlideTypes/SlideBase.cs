
using WebApplication1.ViewModel;

namespace WebApplication1.SlideType
{
    public class SlideBase
    {
        public string? Name { get; set; }
        public ProgressModel? CurrentProgress { get; set; } = null;
        public bool ValidateAnswer(string userAnswer , string CorrectAnswer)
        {
            return CorrectAnswer.Equals(userAnswer);
        }

    }
}
