

using WebApplication1.Contracts;

namespace WebApplication1.Factory
{
    public class FactoryManager : IFactoryManager
    {
        private readonly Lazy<ISlideFactory> _slideFactory;

        public FactoryManager()
        {
            _slideFactory = new Lazy<ISlideFactory>(() => new SlideFactory());
        }

        public ISlideFactory SlideFactory => _slideFactory.Value;
    }
}
