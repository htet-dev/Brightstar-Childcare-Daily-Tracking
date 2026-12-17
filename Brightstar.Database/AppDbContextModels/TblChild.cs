using System;
using System.Collections.Generic;

namespace Brightstar.Database.AppDbContextModels;

public partial class TblChild
{
    public int ChildId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<TblMeal> TblMeals { get; set; } = new List<TblMeal>();
}
