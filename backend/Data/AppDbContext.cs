using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
    }

    public DbSet<User> user { get; set; }

    public DbSet<Student> student { get; set; }

    public DbSet<Parent> parent { get; set; }

    public DbSet<ParentStudent> parentstudent { get; set; }

    public DbSet<Attendance> attendance { get; set; }
    public DbSet<LeaveRequest> leaveRequests { get; set; }
    public DbSet<Test> test { get; set; }
    public DbSet<TestResults> testresults { get; set; }
    public DbSet<Feedback> feedback { get; set; }
    public DbSet<Fee> fee { get; set; }
    public DbSet<FeePayment> feepayment { get; set; }
    public DbSet<Expense> expense { get; set; }
    public DbSet<Staff> staff { get; set; }
    public DbSet<ClassBatch> classbatch { get; set; }
    public DbSet<StudentBatch> studentbatch { get; set; }
    public DbSet<PasswordOtp> passwordOtps { get; set; }
    public DbSet<PasswordHistory> passwordHistories { get; set; }
    public DbSet<Notification> notifications { get; set; }
    public DbSet<NotificationDelivery> notificationDeliveries { get; set; }
    public DbSet<Announcement> announcements { get; set; }
    public DbSet<TeacherRemark> teacherRemarks { get; set; }
    public DbSet<MonthlyReport> monthlyReports { get; set; }
    public DbSet<RegistrationRequest> registrationRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite Primary Key
        modelBuilder.Entity<ParentStudent>() .HasKey(ps => new { ps.ParentId, ps.StudentId });

        modelBuilder.Entity<TestResults>().HasIndex(tr => new { tr.StudentId, tr.TestId }).IsUnique();
        modelBuilder.Entity<Test>().HasIndex(t => new { t.TestName, t.TestDate, t.Class, t.Subject }).IsUnique();

        modelBuilder.Entity<Staff>().HasOne(s => s.User).WithOne(u => u.Staff).HasForeignKey<Staff>(s => s.UserId)
                                            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ClassBatch>().HasOne(cb => cb.Staff).WithMany().HasForeignKey(cb => cb.StaffId)
                                        .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StudentBatch>().HasOne(sb => sb.Student).WithMany(s => s.StudentBatches)
                                .HasForeignKey(sb => sb.StudentId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentBatch>().HasOne(sb => sb.ClassBatch).WithMany().HasForeignKey(sb => sb.BatchId)
                            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PasswordOtp>().HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId)
                            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PasswordOtp>().HasIndex(p => new { p.UserId, p.Purpose });

        modelBuilder.Entity<PasswordHistory>().HasOne(ph => ph.User).WithMany()
                        .HasForeignKey(ph => ph.UserId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Notification>().HasOne(n => n.User).WithMany().HasForeignKey(n => n.UserId)
                                    .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NotificationDelivery>().HasOne(nd => nd.Notification).WithMany()
                         .HasForeignKey(nd => nd.NotificationId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Notification>().HasIndex(n => new { n.UserId, n.IdempotencyKey }).IsUnique();

        modelBuilder.Entity<RegistrationRequest>(entity =>
        {
            entity.HasKey(x => x.Id);

            // Allow multiple historical registration records.
            entity.HasIndex(x => x.Username);

            entity.HasIndex(x => x.Email);

            entity.Property(x => x.Username).HasMaxLength(100).IsRequired();

            entity.Property(x => x.Fullname).HasMaxLength(100).IsRequired();

            entity.Property(x => x.Email).HasMaxLength(100).IsRequired();

            entity.Property(x => x.PasswordHash).IsRequired();

            entity.Property(x => x.RequestedRole).HasMaxLength(10).IsRequired();

            entity.Property(x => x.OtpHash).IsRequired();
            entity.Property(x => x.ApprovedRole).HasMaxLength(10);

            entity.Property(x => x.RejectionReason).HasMaxLength(500);
        });
    }
}
