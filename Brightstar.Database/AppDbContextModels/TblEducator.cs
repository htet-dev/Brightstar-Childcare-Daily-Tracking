using System;
using System.Collections.Generic;

namespace Brightstar.Database.AppDbContextModels;

public partial class TblEducator
{
    public int EducatorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<TblMeal> TblMeals { get; set; } = new List<TblMeal>();
}
