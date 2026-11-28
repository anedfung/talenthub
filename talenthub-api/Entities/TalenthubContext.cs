using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace talenthub.Models;

public partial class TalenthubContext : DbContext
{
    public TalenthubContext()
    {
    }

    public TalenthubContext(DbContextOptions<TalenthubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Evaluation> Evaluations { get; set; }

    public virtual DbSet<EvaluationPeriod> EvaluationPeriods { get; set; }

    public virtual DbSet<OrgDepartment> OrgDepartments { get; set; }

    public virtual DbSet<OrgEmployee> OrgEmployees { get; set; }

    public virtual DbSet<OrgEmployeeCourse> OrgEmployeeCourses { get; set; }

    public virtual DbSet<OrgEmployeeSkill> OrgEmployeeSkills { get; set; }

    public virtual DbSet<OrgJob> OrgJobs { get; set; }

    public virtual DbSet<SecRole> SecRoles { get; set; }

    public virtual DbSet<SecUser> SecUsers { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<SkillCategory> SkillCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__COURSE__3214EC076D3EC287");

            entity.ToTable("COURSE");

            entity.HasIndex(e => e.CourseName, "Uk_Course_CourseName").IsUnique();

            entity.Property(e => e.CourseDescription)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CourseName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EVALUATI__3214EC07B3C93334");

            entity.ToTable("EVALUATION");

            entity.Property(e => e.Comment)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Employee).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("Fk_Evaluation_EmployeeId");

            entity.HasOne(d => d.EvaluationPeriod).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.EvaluationPeriodId)
                .HasConstraintName("Fk_Evaluation_EvaluationPeriodId");
        });

        modelBuilder.Entity<EvaluationPeriod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EVALUATI__3214EC0791A65343");

            entity.ToTable("EVALUATION_PERIOD");

            entity.HasIndex(e => e.EvaluationPeriodName, "Uk_EvaluationPeriod_EvaluationPeriodName").IsUnique();

            entity.Property(e => e.EvaluationPeriodName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OrgDepartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ORG_DEPA__3214EC07F0A1AF9D");

            entity.ToTable("ORG_DEPARTMENT");

            entity.HasIndex(e => e.DepartmentName, "Uk_Department_DepartmentName").IsUnique();

            entity.Property(e => e.DepartmentDescription)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OrgEmployee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ORG_EMPL__3214EC071F4188DE");

            entity.ToTable("ORG_EMPLOYEE");

            entity.HasIndex(e => e.Email, "Uk_Employee_Email").IsUnique();

            entity.HasIndex(e => e.NationalId, "Uk_Employee_NationalId").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NationalId)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Surname)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Department).WithMany(p => p.OrgEmployees)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("Fk_Employee_DepartmentId");

            entity.HasOne(d => d.Job).WithMany(p => p.OrgEmployees)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("Fk_Employee_JobId");
        });

        modelBuilder.Entity<OrgEmployeeCourse>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.CourseId }).HasName("Pk_Employee_Course");

            entity.ToTable("ORG_EMPLOYEE_COURSE");

            entity.HasOne(d => d.Course).WithMany(p => p.OrgEmployeeCourses)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Employee_Course_CourseId");

            entity.HasOne(d => d.Employee).WithMany(p => p.OrgEmployeeCourses)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Employee_Course_EmployeeId");
        });

        modelBuilder.Entity<OrgEmployeeSkill>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.SkillId }).HasName("Pk_Employee_Skill");

            entity.ToTable("ORG_EMPLOYEE_SKILL");

            entity.HasOne(d => d.Employee).WithMany(p => p.OrgEmployeeSkills)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Employee_Skill_EmployeeId");

            entity.HasOne(d => d.Skill).WithMany(p => p.OrgEmployeeSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Employee_Skill_SkillId");
        });

        modelBuilder.Entity<OrgJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ORG_JOB__3214EC075BD8FCE9");

            entity.ToTable("ORG_JOB");

            entity.HasIndex(e => e.JobName, "Uk_Job_JobName").IsUnique();

            entity.Property(e => e.JobDescription)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.JobName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SecRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SEC_ROLE__3214EC073D5426D6");

            entity.ToTable("SEC_ROLE");

            entity.HasIndex(e => e.RoleName, "Uk_Role_RoleName").IsUnique();

            entity.Property(e => e.RoleDescription)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SecUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SEC_USER__3214EC07B2E6CF6F");

            entity.ToTable("SEC_USER");

            entity.HasIndex(e => e.Email, "Uk_User_Email").IsUnique();

            entity.HasIndex(e => e.Username, "Uk_User_Username").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "SecUserRole",
                    r => r.HasOne<SecRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("Fk_User_Role_RoleId"),
                    l => l.HasOne<SecUser>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("Fk_User_Role_UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("Pk_User_Role");
                        j.ToTable("SEC_USER_ROLE");
                    });
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SKILL__3214EC072EC1BA71");

            entity.ToTable("SKILL");

            entity.HasIndex(e => e.SkillName, "Uk_Skill_SkillName").IsUnique();

            entity.Property(e => e.SkillDescription)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SkillName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.SkillCategory).WithMany(p => p.Skills)
                .HasForeignKey(d => d.SkillCategoryId)
                .HasConstraintName("Fk_Skill_SkillCategoryId");
        });

        modelBuilder.Entity<SkillCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SKILL_CA__3214EC074295F001");

            entity.ToTable("SKILL_CATEGORY");

            entity.HasIndex(e => e.SkillCategoryName, "Uk_Skill_Category_SkillCategoryName").IsUnique();

            entity.Property(e => e.SkillCategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
