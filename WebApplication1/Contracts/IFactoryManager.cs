using WebApplication1.Models;
using WebApplication1.SlideType;
using WebApplication1.ViewModel;

namespace WebApplication1.Contracts
{
    public interface IFactoryManager
    {
        ISlideFactory SlideFactory { get; }
        
    }
    public interface ISlideFactory
    {
        public SlideBase DeserializeSlide(string questionType, string jsonData);

    }
}
