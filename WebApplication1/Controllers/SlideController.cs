using Microsoft.AspNetCore.Mvc;
using WebApplication1.Contracts;
using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{

    public class SlideController : Controller
    {
        private readonly IServiceManager _service;
        private readonly IProgressService _progressService;
        public SlideController(IServiceManager service , IProgressService progress)
        {
            _service = service;
            _progressService = progress;
        }

        // 1. Navigate to lesson by URL
        //[RequireLevelAccess]
        [HttpGet]
        [Route("lesson/{url}")]
        public async Task<IActionResult> StartLesson(string url)
        {
            var lesson = await _service.LessonService.GetLesson(url , false);
            if (lesson == null) return NotFound();

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var canAccess = await _progressService.CanAccessLessonAsync(userId, lesson.Id);

            if (canAccess != ExceptionEnum.successful)
            {
                return RedirectToAction("UpgradeRequired", "Payment",
                    new { levelId = lesson.Unit.LevelId });
            }

            var Slide = await _service.SlideService.GetSlide(lesson.Id,1);
            if (Slide == null) return NotFound();

            var lessonProgress = await _progressService.StartOrRestartLessonAsync(userId, lesson.Id);

            return RedirectToAction("ViewSlides", new { SlideUrl = Slide.Url_Id });
        }

        [HttpGet]
        [Route("LessonComplete/{Url}")]
        public async Task<IActionResult> CompleteLesson(string url)
        {
            var lesson = await _service.LessonService.GetLesson(url, false);
            if (lesson == null) return NotFound();

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var canAccess = await _progressService.CanAccessLessonAsync(userId, lesson.Id);

            if (canAccess != ExceptionEnum.successful)
            {
                return RedirectToAction("UpgradeRequired", "Payment",
                    new { levelId = lesson.Unit.LevelId });
            }

            var Slide = await _service.SlideService.GetSlide(lesson.Id, 1);
            if (Slide == null) return NotFound();

            var lessonProgress = await _progressService.StartOrRestartLessonAsync(userId, lesson.Id);

            return RedirectToAction("ViewSlides", new { SlideUrl = Slide.Url_Id });
        }


        [HttpGet]
        public async Task<IActionResult> ViewSlides(Guid SlideUrl)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var slide = await _service.SlideService.GetSlideByUrl(SlideUrl);
            
            if (slide == null) return NotFound();

            var canAccess = await _progressService.CanAccessLessonAsync(userId, slide.lessonId.Value);
            var proInd = await _progressService.UpdateLessonProgressIndex(userId, slide.lessonId.Value, slide.position - 1);
            if (canAccess != ExceptionEnum.successful)
            {
                return RedirectToAction("UpgradeRequired", "Payment",
                    new { levelId = slide.levelId });
            }

            if(slide.MaterTypeId == 7)
            {
                var NextSlideUrl = await _service.SlideService.GetSlide(slide.lessonId.Value, ++slide.position);
                if (NextSlideUrl == null)
                {
                    slide.StatusOfNextSlide = (int)NextSlideStatus.LastSlide;
                    slide.NextSlideUrl = $"/level/{slide.levelLink}";
                }
                else
                {
                    slide.NextSlideUrl = Url.Action("ViewSlides", new { SlideUrl = NextSlideUrl.Url_Id });

                    if (NextSlideUrl.MasterSlideTypeId == 7)
                        slide.StatusOfNextSlide = (int)NextSlideStatus.ReadingSlide;
                    else slide.StatusOfNextSlide = (int)NextSlideStatus.Question;

                }

            }

            slide.SlideContent?.CurrentProgress = await _progressService.GetLessonProgressAsync(userId, slide.lessonId.Value);

            return View(slide.MaterTypeClass,slide);

        }
        
        [HttpPost]
        [Route("~/SubmitSlide")]
        public async Task<IActionResult> SubmitSlide(Guid slideUrl , string answer)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            bool Updateprogress = false;
            try
            {
                var CheckResult =await _service.SlideService.CheckAnswer(slideUrl , answer);
                if (CheckResult == null) throw new Exception();

                var NextSlideUrl = await _service.SlideService.GetSlide(CheckResult.lessonId, CheckResult.Position + 1);
                if(NextSlideUrl == null)
                {
                    int? slidesNum = _service.SlideService.GetSlideNoByLessonID(CheckResult.lessonId);
                    if(slidesNum == null) throw new Exception();

                    if(slidesNum == CheckResult.Position)
                    {
                         Updateprogress = await _progressService.UpdateLessonProgress(userId, CheckResult.lessonId, CheckResult.Position , CheckResult.Check.Value , true);

                        string? LevelUrl = await _service.LevelService.GetLevelUrlByLessonId(CheckResult.lessonId);
                        return Json(new
                        {
                            success = CheckResult.Check,
                            Answer = CheckResult.Answer,
                            lastLesson = true,
                            nextSlideUrl = $"/level/{LevelUrl}"
                        });
                    }

                    else throw new Exception();

                }
                 Updateprogress =await _progressService.UpdateLessonProgress(userId, CheckResult.lessonId, CheckResult.Position , CheckResult.Check.Value);

                return Json(new
                {
                    success = CheckResult.Check,
                    Answer = CheckResult.Answer,
                    lastLesson = false,
                    nextSlideUrl = Url.Action("ViewSlides", new { SlideUrl = NextSlideUrl.Url_Id })
                });

            }
            catch
            {
                return Json(new { success = false, feedback = "An error occurred. Please try again." });
            }
        }

    }
}
