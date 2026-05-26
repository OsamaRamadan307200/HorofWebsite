using Microsoft.AspNetCore.Mvc;
using WebApplication1.Contracts;
using WebApplication1.middleware;
using WebApplication1.Service;

namespace WebApplication1.Controllers
{
    [Route("level")]
    public class LessonController : Controller
    {
        private readonly IServiceManager _service;
        public LessonController(IServiceManager service) => _service = service;

     //   [RequireLevelAccess]
        [HttpGet("{url}")]
        public async Task<IActionResult> Index(string url)
        {
            
            var Units = await _service.UnitService.GetAllUnits(url, false);
            var Level = await _service.LevelService.GetLevel(url, false);
            ViewBag.LevelName = Level.Name;
            return View(Units);
        }
    }
}
