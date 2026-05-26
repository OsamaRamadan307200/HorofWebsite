
using WebApplication1.Contracts;
using WebApplication1.Models;

namespace WebApplication1.Service
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<ILevelService> _levelService;
        private readonly Lazy<IUnitService> _unitService;
        private readonly Lazy<ILessonService> _lessonService;
        private readonly Lazy<ISlideService> _slideService;

        public ServiceManager(HorofContentContext repositoryManager, IFactoryManager factoryManager)
        {
            _levelService = new Lazy<ILevelService>(() => new LevelService(repositoryManager));
            _unitService = new Lazy<IUnitService>(() => new UnitService(repositoryManager));
            _lessonService = new Lazy<ILessonService>(() => new LessonService(repositoryManager));
            _slideService = new Lazy<ISlideService>(() => new SlideService(repositoryManager, factoryManager));
        }
        public ILevelService LevelService => _levelService.Value;

        public IUnitService UnitService => _unitService.Value;

        public ILessonService LessonService => _lessonService.Value;

        public ISlideService SlideService => _slideService.Value;
    }
}
