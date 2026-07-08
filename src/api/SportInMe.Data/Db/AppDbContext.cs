using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportInMe.Core.Entities;

namespace SportInMe.Data.Db;

public sealed class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<WorkoutActivityItem> WorkoutActivityItems => Set<WorkoutActivityItem>();
    public DbSet<MesocycleNotation> MesocycleNotations => Set<MesocycleNotation>();
    public DbSet<MesocycleType> MesocycleTypes => Set<MesocycleType>();
    public DbSet<MesocycleAssignment> MesocycleAssignments => Set<MesocycleAssignment>();
    public DbSet<Metric> Metrics => Set<Metric>();
    public DbSet<UserMetric> UserMetrics => Set<UserMetric>();
    public DbSet<MetricValue> MetricValues => Set<MetricValue>();
    public DbSet<ZoneType> ZoneTypes => Set<ZoneType>();
    public DbSet<Zone> Zones => Set<Zone>();
    public DbSet<UserZone> UserZones => Set<UserZone>();
    public DbSet<ActivityPlace> ActivityPlaces => Set<ActivityPlace>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();
    public DbSet<CoachNote> CoachNotes => Set<CoachNote>();
    public DbSet<DeviceData> DeviceData => Set<DeviceData>();
    public DbSet<DeviceDataLap> DeviceDataLaps => Set<DeviceDataLap>();
    public DbSet<DeviceDataTrackPoint> DeviceDataTrackPoints => Set<DeviceDataTrackPoint>();
    public DbSet<LegacyBlogRecord> LegacyBlogRecords => Set<LegacyBlogRecord>();
    public DbSet<LegacyMedia> LegacyMedia => Set<LegacyMedia>();
    public DbSet<LegacyFileInfo> LegacyFileInfos => Set<LegacyFileInfo>();
    public DbSet<LegacyFile> LegacyFiles => Set<LegacyFile>();
    public DbSet<UserRelation> UserRelations => Set<UserRelation>();
    public DbSet<CoachingCompany> CoachingCompanies => Set<CoachingCompany>();
    public DbSet<CoachingCompanyMember> CoachingCompanyMembers => Set<CoachingCompanyMember>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("sport");

        builder.Entity<AppUser>(e =>
        {
            e.ToTable("users");
            e.Property(u => u.DisplayName).HasMaxLength(256);
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(32);
            e.HasMany(u => u.WorkoutSessions).WithOne().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AppRole>(e => e.ToTable("roles"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<Guid>>(e => e.ToTable("user_roles"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<Guid>>(e => e.ToTable("user_claims"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<Guid>>(e => e.ToTable("user_logins"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<Guid>>(e => e.ToTable("user_tokens"));
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<Guid>>(e => e.ToTable("role_claims"));

        builder.Entity<Activity>(e =>
        {
            e.ToTable("activities");
            e.HasKey(a => a.Id);
            e.Property(a => a.Name).HasMaxLength(128).IsRequired();
            e.Property(a => a.Description).HasMaxLength(512);
            e.Property(a => a.IconUrl).HasMaxLength(512);
            e.HasData(ActivitySeeds.All);
        });

        builder.Entity<WorkoutSession>(e =>
        {
            e.ToTable("workout_sessions");
            e.HasKey(w => w.Id);
            e.Property(w => w.Description).HasMaxLength(2000);
            e.Property(w => w.PreActivityComment).HasMaxLength(2000);
            e.Property(w => w.PostActivityComment).HasMaxLength(2000);
            e.Property(w => w.Tags).HasMaxLength(512);
            e.Property(w => w.HyperLink).HasMaxLength(1024);
            e.HasIndex(w => new { w.UserId, w.WorkoutDate });
            e.HasMany(w => w.Activities).WithOne(a => a.Session).HasForeignKey(a => a.WorkoutSessionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(w => w.CommentRoot).WithMany().HasForeignKey(w => w.CommentRootId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<WorkoutActivityItem>(e =>
        {
            e.ToTable("workout_activity_items");
            e.HasKey(a => a.Id);
            e.Property(a => a.PlaceTitle).HasMaxLength(256);
            e.HasOne(a => a.Activity).WithMany(x => x.WorkoutActivities).HasForeignKey(a => a.ActivityId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.ActivityPlace).WithMany().HasForeignKey(a => a.ActivityPlaceId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(a => new { a.WorkoutSessionId, a.SortOrder }).IsUnique();
        });

        builder.Entity<ActivityPlace>(e =>
        {
            e.ToTable("activity_places");
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).HasMaxLength(128).IsRequired();
            e.HasOne(p => p.Activity).WithMany(a => a.Places).HasForeignKey(p => p.ActivityId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(p => new { p.ActivityId, p.Name }).IsUnique();
            e.HasData(TrainingCoreSeeds.ActivityPlaces);
        });

        builder.Entity<Metric>(e =>
        {
            e.ToTable("metrics");
            e.HasKey(m => m.Id);
            e.Property(m => m.Name).HasMaxLength(200).IsRequired();
            e.Property(m => m.ShortName).HasMaxLength(200).IsRequired();
            e.Property(m => m.Note).HasMaxLength(300);
            e.HasData(TrainingCoreSeeds.Metrics);
        });

        builder.Entity<UserMetric>(e =>
        {
            e.ToTable("user_metrics");
            e.HasKey(m => new { m.UserId, m.MetricId });
            e.HasOne<AppUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Metric).WithMany(m => m.UserMetrics).HasForeignKey(m => m.MetricId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MetricValue>(e =>
        {
            e.ToTable("metric_values");
            e.HasKey(v => new { v.UserId, v.MetricId, v.Date, v.DayTime });
            e.Property(v => v.Value).HasPrecision(12, 3);
            e.HasOne<AppUser>().WithMany().HasForeignKey(v => v.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(v => v.Metric).WithMany(m => m.Values).HasForeignKey(v => v.MetricId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(v => new { v.UserId, v.Date, v.DayTime });
        });

        builder.Entity<ZoneType>(e =>
        {
            e.ToTable("zone_types");
            e.HasKey(t => t.Id);
            e.Property(t => t.Name).HasMaxLength(200).IsRequired();
            e.Property(t => t.Note).HasMaxLength(300);
            e.HasOne(t => t.Activity).WithMany(a => a.ZoneTypes).HasForeignKey(t => t.ActivityId).OnDelete(DeleteBehavior.Restrict);
            e.HasData(TrainingCoreSeeds.ZoneTypes);
        });

        builder.Entity<Zone>(e =>
        {
            e.ToTable("zones");
            e.HasKey(z => z.Id);
            e.Property(z => z.Name).HasMaxLength(200).IsRequired();
            e.Property(z => z.Note).HasMaxLength(300);
            e.HasOne(z => z.ZoneType).WithMany(t => t.Zones).HasForeignKey(z => z.ZoneTypeId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(z => new { z.ZoneTypeId, z.Name }).IsUnique();
            e.HasData(TrainingCoreSeeds.Zones);
        });

        builder.Entity<UserZone>(e =>
        {
            e.ToTable("user_zones");
            e.HasKey(z => new { z.UserId, z.ZoneId });
            e.Property(z => z.ValueMin).HasPrecision(12, 3);
            e.Property(z => z.ValueMax).HasPrecision(12, 3);
            e.HasOne<AppUser>().WithMany().HasForeignKey(z => z.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(z => z.Zone).WithMany(z => z.UserZones).HasForeignKey(z => z.ZoneId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Comment>(e =>
        {
            e.ToTable("comments");
            e.HasKey(c => c.Id);
            e.Property(c => c.Body).HasMaxLength(4000).IsRequired();
            e.HasOne<AppUser>().WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Parent).WithMany(c => c.Replies).HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Root).WithMany().HasForeignKey(c => c.RootId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(c => new { c.RootId, c.Date });
        });

        builder.Entity<StoredFile>(e =>
        {
            e.ToTable("stored_files");
            e.HasKey(f => f.Id);
            e.Property(f => f.StorageKey).HasMaxLength(128).IsRequired();
            e.Property(f => f.MimeType).HasMaxLength(128).IsRequired();
            e.Property(f => f.Name).HasMaxLength(250).IsRequired();
            e.Property(f => f.Extension).HasMaxLength(10).IsRequired();
            e.HasOne<AppUser>().WithMany().HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(f => f.Comment).WithMany(c => c.Files).HasForeignKey(f => f.CommentId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<CoachNote>(e =>
        {
            e.ToTable("coach_notes");
            e.HasKey(n => n.Id);
            e.Property(n => n.Message).HasMaxLength(4000).IsRequired();
            e.HasOne<AppUser>().WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(n => n.CreatorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(n => n.CommentRoot).WithMany().HasForeignKey(n => n.CommentRootId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(n => new { n.UserId, n.Start, n.End });
        });

        builder.Entity<DeviceData>(e =>
        {
            e.ToTable("device_data");
            e.HasKey(d => d.Id);
            e.Property(d => d.FileName).HasMaxLength(250).IsRequired();
            e.Property(d => d.Note).HasMaxLength(2000);
            e.Property(d => d.ActivitySport).HasMaxLength(50);
            e.Property(d => d.DeviceFileId).HasMaxLength(50);
            e.Property(d => d.DurationSeconds).HasPrecision(18, 3);
            e.Property(d => d.DistanceMeters).HasPrecision(18, 3);
            e.HasOne<AppUser>().WithMany().HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Activity).WithMany(a => a.DeviceDataItems).HasForeignKey(d => d.ActivityId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(d => d.WorkoutSession).WithMany(w => w.DeviceDataItems).HasForeignKey(d => d.WorkoutSessionId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(d => d.StoredFile).WithMany().HasForeignKey(d => d.StoredFileId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(d => d.CommentRoot).WithMany().HasForeignKey(d => d.CommentRootId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(d => new { d.UserId, d.LoadTime });
            e.HasIndex(d => d.Status);
        });

        builder.Entity<DeviceDataLap>(e =>
        {
            e.ToTable("device_data_laps");
            e.HasKey(l => l.Id);
            e.Property(l => l.TotalTimeSeconds).HasPrecision(18, 3);
            e.Property(l => l.DistanceMeters).HasPrecision(18, 3);
            e.Property(l => l.MaximumSpeed).HasPrecision(18, 6);
            e.Property(l => l.Calories).HasPrecision(18, 3);
            e.HasOne(l => l.DeviceData).WithMany(d => d.Laps).HasForeignKey(l => l.DeviceDataId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DeviceDataTrackPoint>(e =>
        {
            e.ToTable("device_data_track_points");
            e.HasKey(t => t.Id);
            e.Property(t => t.LatitudeDegrees).HasPrecision(18, 10);
            e.Property(t => t.LongitudeDegrees).HasPrecision(18, 10);
            e.Property(t => t.AltitudeMeters).HasPrecision(18, 3);
            e.Property(t => t.DistanceMeters).HasPrecision(18, 3);
            e.Property(t => t.Cadence).HasPrecision(18, 3);
            e.Property(t => t.Power).HasPrecision(18, 3);
            e.Property(t => t.Speed).HasPrecision(18, 6);
            e.HasOne(t => t.DeviceDataLap).WithMany(l => l.Trackpoints).HasForeignKey(t => t.DeviceDataLapId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(t => new { t.DeviceDataLapId, t.Time });
        });

        builder.Entity<MesocycleNotation>(e =>
        {
            e.ToTable("mesocycle_notations");
            e.HasKey(n => n.Id);
            e.Property(n => n.Name).HasMaxLength(300).IsRequired();
            e.HasData(MesocycleSeeds.Notations);
        });

        builder.Entity<MesocycleType>(e =>
        {
            e.ToTable("mesocycle_types");
            e.HasKey(t => t.Id);
            e.Property(t => t.Name).HasMaxLength(50).IsRequired();
            e.Property(t => t.DisplayName).HasMaxLength(128).IsRequired();
            e.Property(t => t.Description).HasMaxLength(512);
            e.Property(t => t.Color).HasMaxLength(20).IsRequired();
            e.HasOne(t => t.Notation).WithMany(n => n.Types).HasForeignKey(t => t.MesocycleNotationId).OnDelete(DeleteBehavior.Restrict);
            e.HasData(MesocycleSeeds.Types);
        });

        builder.Entity<MesocycleAssignment>(e =>
        {
            e.ToTable("mesocycle_assignments");
            e.HasKey(a => a.Id);
            e.Property(a => a.Note).HasMaxLength(512);
            e.HasOne(a => a.MesocycleType).WithMany(t => t.Assignments).HasForeignKey(a => a.MesocycleTypeId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(a => new { a.UserId, a.StartDate }).IsUnique();
        });

        builder.Entity<LegacyBlogRecord>(e =>
        {
            e.ToTable("BlogRecord", "legacy_mssql", t => t.ExcludeFromMigrations());
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(300).IsRequired();
            e.Property(x => x.Text).IsRequired();
        });

        builder.Entity<LegacyMedia>(e =>
        {
            e.ToTable("Media", "legacy_mssql", t => t.ExcludeFromMigrations());
            e.HasKey(x => x.Id);
        });

        builder.Entity<LegacyFileInfo>(e =>
        {
            e.ToTable("FileInfo", "legacy_mssql", t => t.ExcludeFromMigrations());
            e.HasKey(x => x.Id);
            e.Property(x => x.FileId).IsRequired();
            e.Property(x => x.MimeType).IsRequired();
            e.Property(x => x.Name).IsRequired();
            e.Property(x => x.Extension).HasMaxLength(10).IsRequired();
        });

        builder.Entity<LegacyFile>(e =>
        {
            e.ToTable("File", "legacy_mssql", t => t.ExcludeFromMigrations());
            e.HasKey(x => x.Id);
            e.Property(x => x.Extension).HasMaxLength(10).IsRequired();
            e.Property(x => x.Body).IsRequired();
        });

        builder.Entity<UserRelation>(e =>
        {
            e.ToTable("user_relations");
            e.HasKey(r => new { r.UserForWhomId, r.UserWhoId });
            e.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserForWhomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserWhoId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(r => new { r.UserWhoId, r.IsTrainer });
        });

        builder.Entity<CoachingCompany>(e =>
        {
            e.ToTable("coaching_companies");
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).HasMaxLength(256).IsRequired();
            e.Property(c => c.Website).HasMaxLength(512);
            e.Property(c => c.Description).HasMaxLength(4000);
            e.HasMany(c => c.Members).WithOne(m => m.CoachingCompany).HasForeignKey(m => m.CoachingCompanyId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CoachingCompanyMember>(e =>
        {
            e.ToTable("coaching_company_members");
            e.HasKey(m => m.Id);
            e.Property(m => m.Note).HasMaxLength(2000);
            e.HasOne<AppUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(m => new { m.CoachingCompanyId, m.UserId }).IsUnique();
            e.HasIndex(m => new { m.UserId, m.IsAdmin });
        });
    }
}
