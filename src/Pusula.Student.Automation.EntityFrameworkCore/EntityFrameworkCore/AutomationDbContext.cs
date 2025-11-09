using Microsoft.EntityFrameworkCore;
using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Comments;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Grades;
using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Students;
using Pusula.Student.Automation.Teachers;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace Pusula.Student.Automation.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class AutomationDbContext :AbpDbContext<AutomationDbContext>,IIdentityDbContext,ITenantManagementDbContext
{



    // 🔹 Domain Entity DbSet’leri
    public DbSet<Ogrenci> Students { get; set; } = null!;
    public DbSet<Teacher> Teachers { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<StudentCourse> StudentCourses { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;
    public DbSet<Attendance> Attendances { get; set; } = null!;
    public DbSet<Grade> Grades { get; set; } = null!;
    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public AutomationDbContext(DbContextOptions<AutomationDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        builder.Entity<Ogrenci>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "Students", StudentAutomationConsts.DbSchema);

            b.Property(x => x.Name).IsRequired().HasMaxLength(StudentConsts.MaxNameLength);
            b.Property(x => x.Surname).IsRequired().HasMaxLength(StudentConsts.MaxSurnameLength);
            b.Property(x => x.Email).HasMaxLength(StudentConsts.MaxEmailLength);
            b.Property(x => x.Gender).HasMaxLength(StudentConsts.MaxGenderLength);
            b.Property(x => x.PhoneNumber).HasMaxLength(StudentConsts.MaxPhoneNumberLength);

            b.HasMany(x => x.StudentCourses)
                .WithOne(x => x.Student)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.User)              
                .WithMany()                   
                .HasForeignKey(x => x.UserId)  
                .OnDelete(DeleteBehavior.Restrict); 


            b.ConfigureByConvention();
        });


        builder.Entity<Teacher>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "Teachers", StudentAutomationConsts.DbSchema);

            b.Property(x => x.Name).IsRequired().HasMaxLength(TeacherConsts.MaxNameLength);
            b.Property(x => x.Surname).IsRequired().HasMaxLength(TeacherConsts.MaxSurnameLength);
            b.Property(x => x.Email).HasMaxLength(TeacherConsts.MaxEmailLength);
            b.Property(x => x.Gender).HasMaxLength(TeacherConsts.MaxGenderLength);
            b.Property(x => x.PhoneNumber).HasMaxLength(TeacherConsts.MaxPhoneNumberLength);

            b.HasOne(x => x.User)              // Navigation property ismi belirtildi
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.Courses)
                .WithOne(x => x.Teacher)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            b.ConfigureByConvention();
        });

        // ✅ Course
        builder.Entity<Course>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "Courses", StudentAutomationConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Name).IsRequired().HasMaxLength(CourseConsts.MaxNameLength);
            b.Property(x => x.CourseCode).HasMaxLength(CourseConsts.MaxCourseCodeLength);
            b.Property(x => x.Credit).IsRequired();
            b.Property(x => x.Status).HasConversion<int>();

            b.HasOne(x => x.Teacher)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(x => x.StudentCourses)
                .WithOne(x => x.Course)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ✅ StudentCourse
        builder.Entity<StudentCourse>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "StudentCourses", StudentAutomationConsts.DbSchema);
            b.ConfigureByConvention();

            b.HasOne(x => x.Student)
                .WithMany(x => x.StudentCourses)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Course)
                .WithMany(x => x.StudentCourses)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.Grades)
                .WithOne(x => x.StudentCourse)
                .HasForeignKey(x => x.StudentCourseId)
                .OnDelete(DeleteBehavior.Cascade);


            b.HasMany(x => x.Comments)
                .WithOne(x => x.StudentCourse)
                .HasForeignKey(x => x.StudentCourseId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.Attendances)
                .WithOne(x => x.StudentCourse)
                .HasForeignKey(x => x.StudentCourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ✅ Attendance
        builder.Entity<Attendance>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "Attendances", StudentAutomationConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Date).IsRequired();
            b.Property(x => x.IsPresent).IsRequired();
        });

        // ✅ Comment
        builder.Entity<Comment>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "Comments", StudentAutomationConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Content).IsRequired().HasMaxLength(CommentConsts.MaxContentLength);
        });

        // ✅ Grade
        builder.Entity<Grade>(b =>
        {
            b.ToTable(StudentAutomationConsts.DbTablePrefix + "Grades", StudentAutomationConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(x => x.Score)
                .IsRequired()
                .HasColumnType("decimal(5,2)");
        });





    }
}
