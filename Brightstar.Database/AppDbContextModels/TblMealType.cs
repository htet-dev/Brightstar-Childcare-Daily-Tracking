using System;
using System.Collections.Generic;

namespace Brightstar.Database.AppDbContextModels;

public partial class TblMealType
{
    public int MealTypeId { get; set; }

    public string MealTypeName { get; set; } = null!;

    public virtual ICollection<TblMeal> TblMeals { get; set; } = new List<TblMeal>();
}
