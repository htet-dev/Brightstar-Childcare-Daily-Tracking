using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Brightstar.Database.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblChild> TblChildren { get; set; }

    public virtual DbSet<TblEducator> TblEducators { get; set; }

    public virtual DbSet<TblMeal> TblMeals { get; set; }

    public virtual DbSet<TblMealType> TblMealTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-J11BIHB\\MSSQLSERVER01;Database=Brightstar;User ID=sa;Password=sasa@123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblChild>(entity =>
        {
            entity.HasKey(e => e.ChildId).HasName("PK__Tbl_Chil__BEFA071638D37DEC");

            entity.ToTable("Tbl_Children");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblEducator>(entity =>
        {
            entity.HasKey(e => e.EducatorId).HasName("PK__Tbl_Educ__1F85B33BE9975238");

            entity.ToTable("Tbl_Educators");

            entity.HasIndex(e => e.Email, "UQ__Tbl_Educ__A9D10534397167B3").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblMeal>(entity =>
        {
            entity.HasKey(e => e.MealId).HasName("PK__Tbl_Meal__ACF6A63D81347009");

            entity.ToTable("Tbl_Meals");

            entity.Property(e => e.AmountEaten).HasMaxLength(30);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FoodDescription).HasMaxLength(500);
            entity.Property(e => e.MealDateTime).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.Child).WithMany(p => p.TblMeals)
                .HasForeignKey(d => d.ChildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Meals_Tbl_Children");

            entity.HasOne(d => d.Educator).WithMany(p => p.TblMeals)
                .HasForeignKey(d => d.EducatorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Meals_Tbl_Educators");

            entity.HasOne(d => d.MealType).WithMany(p => p.TblMeals)
                .HasForeignKey(d => d.MealTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Meals_Tbl_MealTypes");
        });

        modelBuilder.Entity<TblMealType>(entity =>
        {
            entity.HasKey(e => e.MealTypeId).HasName("PK__Tbl_Meal__702B379E49E0722A");

            entity.ToTable("Tbl_MealTypes");

            entity.HasIndex(e => e.MealTypeName, "UQ__Tbl_Meal__AD59048C83EA3FB7").IsUnique();

            entity.Property(e => e.MealTypeName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
