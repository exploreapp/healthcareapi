
using System.Reflection.Emit;
using HealthCare.Models.auth;
using HealthCare.Models.response;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Models.Context
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Devices> Devices { get; set; } = default!;
        public DbSet<LoginHistory> LoginHistories { get; set; } = default!;
        public DbSet<Profiles> Profiles { get; set; } = default!;
        public DbSet<ProfileResponse> ProfileResponse { get; set; } = default!;
        public DbSet<UserProfileImages> UserProfileImages { get; set; } = default!;

        public DbSet<Comment> Comments { get; set; } = default!;
        public DbSet<CommentLike> CommentLikes { get; set; } = default!;
        public DbSet<PhoneVerified> PhoneVerifieds { get; set; } = default!;

        public DbSet<Property> Properties { get; set; } = null!;
        public DbSet<RolePermission> RolePermissions { get; set; } = null!;
        public DbSet<Permission> Permissions { get; set; } = null!;
        public DbSet<Role> Role { get; set; } = null!;

        public DbSet<Departments> Departments { get; set; } = null!;

        public DbSet<PropertyImages> PropertyImages { get; set; } = null!;
        public DbSet<PropertyImagesDto> PropertyImagesDtos { get; set; } = null!;
        public DbSet<PropertyReview> PropertyReviews { get; set; } = null!;
        public DbSet<WorkingTimes> WorkingTimes { get; set; } = null!;
        public DbSet<WorkingTimesDto> WorkingTimesDtos { get; set; } = null!;

        public DbSet<Schedules> Schedules { get; set; } = null!;
        public DbSet<Adverties> Adverties { get; set; } = null!;
        public DbSet<PropertySpecialists> PropertySpecialists { get; set; } = null!;
        public DbSet<PropertySpecialistsDto> PropertySpecialistsDto { get; set; } = null!;
        public DbSet<PropertyView> PropertyViews { get; set; }
        public DbSet<SearchResultResponse> SearchResultResponses { get; set; } = null!;

        public DbSet<SearchHistory> SearchHistories { get; set; } = null!;
        public DbSet<SearchResults> SearchResults { get; set; } = null!;
        public DbSet<Item> Items { get; set; } = null!;

        public DbSet<Doctors> Doctors { get; set; } = null!;

        public DbSet<DataChange> DataChanges { get; set; } = null!;

        public DbSet<PropertyFavorites> PropertyFavorites { get; set; } = null!;

        public DbSet<ScheduleDto> ScheduleDtos { get; set; } = null!;

        public DbSet<ScheduleDtoView> ScheduleDtoViews { get; set; } = null!;

        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Relative> Relatives { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;

        public DbSet<AppointmentDto> AppointmentDtos { get; set; } = null!;

        public DbSet<AppointmentDtoUp> AppointmentDtoUps { get; set; } = null!;

        public DbSet<ScheduleDoctor> ScheduleDoctors { get; set; } = null!;

        public DbSet<Notifications> Notifications { get; set; } = null!;

        public DbSet<DoctorsProfile> DoctorsProfiles { get; set; } = null!;

        public DbSet<PropertyType> PropertyTypes { get; set; } = null!;

        public DbSet<DoctorSchedules> DoctorSchedules { get; set; } = null!;

        public DbSet<DoctorsProfileDetails> DoctorsProfileDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // important! Identity keys are configured here


            builder.Entity<Appointment>()
            .Property(a => a.AppointmentTime)
            .HasColumnType("time(7)");

            // Configure Comments and Likes
            builder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Property>()
            .Property(p => p.Location)
            .HasColumnType("geography");

            builder.Entity<Comment>()
                .HasMany(c => c.Replies)
                .WithOne(c => c.ParentComment)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CommentLike>()
                .HasIndex(cl => new { cl.CommentId, cl.UserId })
            .IsUnique();

            builder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany()
                .HasForeignKey(rp => rp.PermissionId);

            builder.Entity<PropertyView>()
            .ToView("vw_properties") // map to view
            .HasKey(p => p.PropertyId);

            builder.Entity<SearchResults>()
            .HasNoKey()
            .ToView("vw_search_properties"); // map to view
                                             //.HasKey(p => p.Id);

            builder.Entity<ScheduleDto>()
            .HasNoKey()
            .ToView("vw_schedule_up_coming");

            builder.Entity<ScheduleDtoView>()
            .HasNoKey()
            .ToView("vw_schedule");

            builder.Entity<AppointmentDto>()
              .HasNoKey()
              .ToView("vw_appointment");


            builder.Entity<AppointmentDtoUp>()
              .HasNoKey()
              .ToView("vw_appointment_up");

            builder.Entity<ScheduleDoctor>()
             .HasNoKey()
             .ToView("vw_schedule_doctor");

            builder.Entity<DoctorsProfile>()
           .HasNoKey()
           .ToView("vw_DoctorProfile");

            builder.Entity<DoctorsProfileDetails>()
           .HasNoKey()
           .ToView("vw_doctor_profile_detail");
        }
    }
}

