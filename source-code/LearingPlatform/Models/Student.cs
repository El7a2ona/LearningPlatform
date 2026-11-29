using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Index("GuardianId", Name = "IX_Students_GuardianId")]
public partial class Student
{
    [Key]
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("first_name")]
    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [Column("second_name")]
    [StringLength(50)]
    public string SecondName { get; set; } = null!;

    [Column("age")]
    public int? Age { get; set; }

    [Column("study_year")]
    [StringLength(50)]
    public string StudyYear { get; set; } = null!;

    [Column("school")]
    [StringLength(100)]
    public string? School { get; set; }

    [Column("guardian_id")]
    public int? GuardianId { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; } = new List<AssignmentSubmission>();

    [InverseProperty("Student")]
    public virtual ICollection<CourseReview> CourseReviews { get; set; } = new List<CourseReview>();

    [InverseProperty("Student")]
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [InverseProperty("SubmitterStudent")]
    public virtual ICollection<FeedbackTicket> FeedbackTickets { get; set; } = new List<FeedbackTicket>();

    [ForeignKey("GuardianId")]
    [InverseProperty("StudentsNavigation")]
    public virtual Guardian? Guardian { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();

    [InverseProperty("Student")]
    public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();

    [InverseProperty("Student")]
    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    [ForeignKey("StudentId")]
    [InverseProperty("Students")]
    public virtual ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();
}
