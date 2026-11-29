using System;
using System.Collections.Generic;
using LearingPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.data;

public partial class ProgrammingEduDbContext : DbContext
{
    public ProgrammingEduDbContext()
    {
    }

    public ProgrammingEduDbContext(DbContextOptions<ProgrammingEduDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Assignment> Assignments { get; set; }

    public virtual DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }

    public virtual DbSet<Choice> Choices { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseReview> CourseReviews { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<FeedbackTicket> FeedbackTickets { get; set; }

    public virtual DbSet<Guardian> Guardians { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<LessonProgress> LessonProgresses { get; set; }

    public virtual DbSet<Mcq> Mcqs { get; set; }

    public virtual DbSet<Module> Modules { get; set; }

    public virtual DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    public virtual DbSet<QuestionWritten> QuestionWrittens { get; set; }

    public virtual DbSet<QuizAttempt> QuizAttempts { get; set; }

    public virtual DbSet<QuizLesson> QuizLessons { get; set; }

    public virtual DbSet<QuizModule> QuizModules { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TeachingAssistant> TeachingAssistants { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost,1433;Database=ProgrammingEduDB;User Id=sa;Password=YourPassw0rd;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.Property(e => e.DateJoined).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Admin_date_joined");
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Assignment_created_at");

            entity.HasOne(d => d.Lesson).WithMany(p => p.Assignments).HasConstraintName("FK_Assignment_Lesson");
        });

        modelBuilder.Entity<AssignmentSubmission>(entity =>
        {
            entity.Property(e => e.Status).HasDefaultValue("Submitted", "DF_Submission_status");
            entity.Property(e => e.SubmittedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Submission_submitted");

            entity.HasOne(d => d.Assignment).WithMany(p => p.AssignmentSubmissions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentSubmission_Assignment");

            entity.HasOne(d => d.Student).WithMany(p => p.AssignmentSubmissions).HasConstraintName("FK_AssignmentSubmission_Students");
        });

        modelBuilder.Entity<Choice>(entity =>
        {
            entity.HasOne(d => d.Mcq).WithMany(p => p.Choices).HasConstraintName("FK_Choices_MCQ");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("TR_Courses_InsteadOfDelete"));

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Courses_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Pending", "DF_Courses_status");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Courses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Courses_Teachers");

            entity.HasMany(d => d.Assistants).WithMany(p => p.Courses)
                .UsingEntity<Dictionary<string, object>>(
                    "CourseTum",
                    r => r.HasOne<TeachingAssistant>().WithMany()
                        .HasForeignKey("AssistantId")
                        .HasConstraintName("FK_Course_TA_TeachingAssistant"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .HasConstraintName("FK_Course_TA_Courses"),
                    j =>
                    {
                        j.HasKey("CourseId", "AssistantId");
                        j.ToTable("Course_TA");
                        j.HasIndex(new[] { "AssistantId" }, "IX_CourseTA_AssistantId");
                        j.IndexerProperty<int>("CourseId").HasColumnName("course_id");
                        j.IndexerProperty<int>("AssistantId").HasColumnName("assistant_id");
                    });
        });

        modelBuilder.Entity<CourseReview>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_CourseReview_created");
            entity.Property(e => e.Status).HasDefaultValue("Visible", "DF_CourseReview_status");

            entity.HasOne(d => d.Course).WithMany(p => p.CourseReviews)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseReview_Courses");

            entity.HasOne(d => d.Student).WithMany(p => p.CourseReviews).HasConstraintName("FK_CourseReview_Students");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.Property(e => e.AccessStatus).HasDefaultValue("Active", "DF_Enrollment_access");
            entity.Property(e => e.Date).HasDefaultValueSql("(sysutcdatetime())", "DF_Enrollment_date");

            entity.HasOne(d => d.Course).WithMany(p => p.Enrollments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Courses");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments).HasConstraintName("FK_Enrollment_Students");
        });

        modelBuilder.Entity<FeedbackTicket>(entity =>
        {
            entity.HasIndex(e => e.ResolvedByAdminId, "IX_FeedbackTicket_AdminId").HasFilter("([resolved_by_admin_id] IS NOT NULL)");

            entity.HasIndex(e => e.SubmitterStudentId, "IX_FeedbackTicket_StudentId").HasFilter("([submitter_student_id] IS NOT NULL)");

            entity.HasIndex(e => e.SubmitterTeacherId, "IX_FeedbackTicket_TeacherId").HasFilter("([submitter_teacher_id] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_FeedbackTicket_created");
            entity.Property(e => e.Status).HasDefaultValue("Pending", "DF_FeedbackTicket_status");

            entity.HasOne(d => d.ResolvedByAdmin).WithMany(p => p.FeedbackTickets)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_FeedbackTicket_Admin");

            entity.HasOne(d => d.SubmitterStudent).WithMany(p => p.FeedbackTickets)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FeedbackTicket_Students");

            entity.HasOne(d => d.SubmitterTeacher).WithMany(p => p.FeedbackTickets)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FeedbackTicket_Teachers");
        });

        modelBuilder.Entity<Guardian>(entity =>
        {
            entity.HasMany(d => d.Students).WithMany(p => p.Guardians)
                .UsingEntity<Dictionary<string, object>>(
                    "Monitorship",
                    r => r.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentId")
                        .HasConstraintName("FK_Monitorship_Students"),
                    l => l.HasOne<Guardian>().WithMany()
                        .HasForeignKey("GuardianId")
                        .HasConstraintName("FK_Monitorship_Guardian"),
                    j =>
                    {
                        j.HasKey("GuardianId", "StudentId");
                        j.ToTable("Monitorship");
                        j.HasIndex(new[] { "StudentId" }, "IX_Monitorship_StudentId");
                        j.IndexerProperty<int>("GuardianId").HasColumnName("guardian_id");
                        j.IndexerProperty<int>("StudentId").HasColumnName("student_id");
                    });
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasOne(d => d.Module).WithMany(p => p.Lessons).HasConstraintName("FK_Lesson_Modules");
        });

        modelBuilder.Entity<LessonProgress>(entity =>
        {
            entity.Property(e => e.LastAccessed).HasDefaultValueSql("(sysutcdatetime())", "DF_LessonProgress_last_accessed");
            entity.Property(e => e.Status).HasDefaultValue("InProgress", "DF_LessonProgress_status");

            entity.HasOne(d => d.Lesson).WithMany(p => p.LessonProgresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LessonProgress_Lesson");

            entity.HasOne(d => d.Student).WithMany(p => p.LessonProgresses).HasConstraintName("FK_LessonProgress_Students");
        });

        modelBuilder.Entity<Mcq>(entity =>
        {
            entity.HasOne(d => d.QuizLesson).WithMany(p => p.Mcqs)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MCQ_QuizLesson");

            entity.HasOne(d => d.QuizModule).WithMany(p => p.Mcqs)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MCQ_QuizModule");
        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("TR_Modules_InsteadOfDelete"));

            entity.Property(e => e.ReleaseType).HasDefaultValue("Progressive", "DF_Modules_release");

            entity.HasOne(d => d.Course).WithMany(p => p.Modules)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Modules_Courses");
        });

        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Payment_created");
            entity.Property(e => e.Status).HasDefaultValue("Pending", "DF_Payment_status");

            entity.HasOne(d => d.Course).WithMany(p => p.PaymentTransactions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentTransaction_Courses");

            entity.HasOne(d => d.Student).WithMany(p => p.PaymentTransactions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentTransaction_Students");

            entity.HasOne(d => d.Teacher).WithMany(p => p.PaymentTransactions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentTransaction_Teachers");
        });

        modelBuilder.Entity<QuestionWritten>(entity =>
        {
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_QuestionWritten_status");

            entity.HasOne(d => d.QuizLesson).WithMany(p => p.QuestionWrittens)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QuestionWritten_QuizLesson");

            entity.HasOne(d => d.QuizModule).WithMany(p => p.QuestionWrittens)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QuestionWritten_QuizModule");
        });

        modelBuilder.Entity<QuizAttempt>(entity =>
        {
            entity.HasIndex(e => e.QuizLessonId, "IX_QuizAttempt_QuizLessonId").HasFilter("([quiz_lesson_id] IS NOT NULL)");

            entity.HasIndex(e => e.QuizModuleId, "IX_QuizAttempt_QuizModuleId").HasFilter("([quiz_module_id] IS NOT NULL)");

            entity.HasIndex(e => new { e.StudentId, e.QuizLessonId, e.AttemptNumber }, "UX_QuizAttempt_Lesson")
                .IsUnique()
                .HasFilter("([quiz_lesson_id] IS NOT NULL)");

            entity.HasIndex(e => new { e.StudentId, e.QuizModuleId, e.AttemptNumber }, "UX_QuizAttempt_Module")
                .IsUnique()
                .HasFilter("([quiz_module_id] IS NOT NULL)");

            entity.Property(e => e.AttemptNumber).HasDefaultValue(1, "DF_QuizAttempt_number");
            entity.Property(e => e.StartedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_QuizAttempt_started");

            entity.HasOne(d => d.QuizLesson).WithMany(p => p.QuizAttempts).HasConstraintName("FK_QuizAttempt_QuizLesson");

            entity.HasOne(d => d.QuizModule).WithMany(p => p.QuizAttempts).HasConstraintName("FK_QuizAttempt_QuizModule");

            entity.HasOne(d => d.Student).WithMany(p => p.QuizAttempts).HasConstraintName("FK_QuizAttempt_Students");
        });

        modelBuilder.Entity<QuizLesson>(entity =>
        {
            entity.Property(e => e.QuizOrder).HasDefaultValue(1, "DF_QuizLesson_order");

            entity.HasOne(d => d.Lesson).WithMany(p => p.QuizLessons).HasConstraintName("FK_QuizLesson_Lesson");
        });

        modelBuilder.Entity<QuizModule>(entity =>
        {
            entity.Property(e => e.QuizOrder).HasDefaultValue(1, "DF_QuizModule_order");

            entity.HasOne(d => d.Module).WithOne(p => p.QuizModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizModule_Modules");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasOne(d => d.Guardian).WithMany(p => p.StudentsNavigation).HasConstraintName("FK_Students_Guardian");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.Property(e => e.ExperienceYear).HasDefaultValue(0, "DF_Teachers_experience");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
