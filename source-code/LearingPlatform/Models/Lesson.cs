using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("Lesson")]
[Index("ModuleId", Name = "IX_Lesson_ModuleId")]
public partial class Lesson
{
    [Key]
    [Column("lesson_id")]
    public int LessonId { get; set; }

    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }

    [Column("video_url")]
    [StringLength(500)]
    public string? VideoUrl { get; set; }

    [Column("lesson_order")]
    public int LessonOrder { get; set; }

    [Column("module_id")]
    public int ModuleId { get; set; }

    [InverseProperty("Lesson")]
    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    [InverseProperty("Lesson")]
    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();

    [ForeignKey("ModuleId")]
    [InverseProperty("Lessons")]
    public virtual Module Module { get; set; } = null!;

    [InverseProperty("Lesson")]
    public virtual ICollection<QuizLesson> QuizLessons { get; set; } = new List<QuizLesson>();
}
