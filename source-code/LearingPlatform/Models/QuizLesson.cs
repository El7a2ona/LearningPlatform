using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("QuizLesson")]
[Index("LessonId", Name = "IX_QuizLesson_LessonId")]
public partial class QuizLesson
{
    [Key]
    [Column("quiz_lesson_id")]
    public int QuizLessonId { get; set; }

    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column("total_marks", TypeName = "decimal(5, 2)")]
    public decimal TotalMarks { get; set; }

    [Column("quiz_order")]
    public int QuizOrder { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("lesson_id")]
    public int LessonId { get; set; }

    [ForeignKey("LessonId")]
    [InverseProperty("QuizLessons")]
    public virtual Lesson Lesson { get; set; } = null!;

    [InverseProperty("QuizLesson")]
    public virtual ICollection<Mcq> Mcqs { get; set; } = new List<Mcq>();

    [InverseProperty("QuizLesson")]
    public virtual ICollection<QuestionWritten> QuestionWrittens { get; set; } = new List<QuestionWritten>();

    [InverseProperty("QuizLesson")]
    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
}
