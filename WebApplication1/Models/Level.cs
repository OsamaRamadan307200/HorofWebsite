using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Level
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public bool Status { get; set; }

    public int? Position { get; set; }
    public string? Pic_Icon { get; set; }

    public DateTime CreatedAt { get; set; }
    public decimal Price { get; set; } = 0m;

    public bool IsActive { get; set; } = true;

    public bool RequiresPayment { get; set; } = false;

    public string? Features { get; set; }

    public string Url { get; set; } = null!;

    public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
}
