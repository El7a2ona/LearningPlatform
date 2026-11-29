using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("QuizAttempt")]
[Index("StudentId", Name = "IX_QuizAttempt_StudentId")]
public partial class QuizAttempt
{
    [Key]
    [Column("attempt_id")]
    public int AttemptId { get; set; }

    [Column("started_at")]
    public DateTime StartedAt { get; set; }

    [Column("submitted_at")]
    public DateTime? SubmittedAt { get; set; }

    [Column("attempt_number")]
    public int AttemptNumber { get; set; }

    [Column("grade", TypeName = "decimal(5, 2)")]
    public decimal? Grade { get; set; }

    [Column("feedback")]
    public string? Feedback { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("quiz_module_id")]
    public int? QuizModuleId { get; set; }

    [Column("quiz_lesson_id")]
    public int? QuizLessonId { get; set; }

    [ForeignKey("QuizLessonId")]
    [InverseProperty("QuizAttempts")]
    public virtual QuizLesson? QuizLesson { get; set; }

    [ForeignKey("QuizModuleId")]
    [InverseProperty("QuizAttempts")]
    public virtual QuizModule? QuizModule { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("QuizAttempts")]
    public virtual Student Student { get; set; } = null!;
}
