using System;
using System.Collections.Generic;

namespace WebApplication1.Models;


public partial class Slide
{
    public int Id { get; set; }

    public string? Name { get; set; }
    public Guid? Url_Id { get; set; }
    public string? Description { get; set; }

    public bool Status { get; set; }

    public int? Position { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? SlideContent { get; set; }
    public string? Answer { get; set; }
    public int? points { get; set; }

    public int? MasterSlideTypeId { get; set; }

    public int LessonId { get; set; }

    public virtual Lesson Lesson { get; set; } = null!;

    public virtual MasterSlideType? MasterSlideType { get; set; }
}
