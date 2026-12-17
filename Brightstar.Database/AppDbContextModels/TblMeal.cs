using System;
using System.Collections.Generic;

namespace Brightstar.Database.AppDbContextModels;

public partial class TblMeal
{
    public int MealId { get; set; }

    public int ChildId { get; set; }

    public int EducatorId { get; set; }

    public int MealTypeId { get; set; }

    public string FoodDescription { get; set; } = null!;

    public string AmountEaten { get; set; } = null!;

    public DateTime MealDateTime { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual TblChild Child { get; set; } = null!;

    public virtual TblEducator Educator { get; set; } = null!;

    public virtual TblMealType MealType { get; set; } = null!;
}
