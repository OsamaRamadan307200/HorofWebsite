using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

public partial class HorofContentContext : IdentityDbContext<ApplicationUser>
{
    public HorofContentContext()
    {
    }

    public HorofContentContext(DbContextOptions<HorofContentContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Level> Levels { get; set; }

    public virtual DbSet<MasterSlideType> MasterSlideTypes { get; set; }

    public virtual DbSet<Slide> Slides { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<UserProgress> UserProgress { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }
    public DbSet<UserSlideProgress> UserSlideProgress { get; set; }
    public DbSet<Achievement> Achievements { get; set; }
    public DbSet<UserAchievement> UserAchievements { get; set; }
    public DbSet<UserActivityLog> UserActivityLogs { get; set; }
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
    public DbSet<LevelPricing> LevelPricing { get; set; }
    public DbSet<LessonProgress> LessonProgress { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.HasKey(l => new { l.LoginProvider, l.ProviderKey });
        });

        modelBuilder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.HasKey(r => new { r.UserId, r.RoleId });
        });

        modelBuilder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.HasKey(t => new { t.UserId, t.LoginProvider, t.Name });
        });
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasIndex(e => e.UnitId, "IX_Lessons_UnitId");

            entity.Property(e => e.Url).HasDefaultValue("");

            entity.HasOne(d => d.Unit).WithMany(p => p.Lessons).HasForeignKey(d => d.UnitId);
        });

        modelBuilder.Entity<Level>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("LevelsUrlTrigger"));

            entity.Property(e => e.Url).HasDefaultValue("");
        });

        modelBuilder.Entity<MasterSlideType>(entity =>
        {
            entity.ToTable("MasterSlideType");
        });

        modelBuilder.Entity<Slide>(entity =>
        {
            entity.HasIndex(e => e.LessonId, "IX_Slides_LessonId");

            entity.HasIndex(e => e.MasterSlideTypeId, "IX_Slides_MasterSlideTypeId");

            entity.HasOne(d => d.Lesson).WithMany(p => p.Slides).HasForeignKey(d => d.LessonId);

            entity.HasOne(d => d.MasterSlideType).WithMany(p => p.Slides).HasForeignKey(d => d.MasterSlideTypeId);
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.ToTable("units");

            entity.HasIndex(e => e.LevelId, "IX_units_LevelId");

            entity.Property(e => e.Url).HasDefaultValue("");

            entity.HasOne(d => d.Level).WithMany(p => p.Units).HasForeignKey(d => d.LevelId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
