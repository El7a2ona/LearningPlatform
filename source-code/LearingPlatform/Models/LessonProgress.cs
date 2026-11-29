using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("LessonProgress")]
[Index("LessonId", Name = "IX_LessonProgress_LessonId")]
[Index("StudentId", "LessonId", Name = "UQ_LessonProgress_Student_Lesson", IsUnique = true)]
public partial class LessonProgress
{
    [Key]
    [Column("progress_id")]
    public int ProgressId { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("last_accessed")]
    public DateTime LastAccessed { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("lesson_id")]
    public int LessonId { get; set; }

    [ForeignKey("LessonId")]
    [InverseProperty("LessonProgresses")]
    public virtual Lesson Lesson { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("LessonProgresses")]
    public virtual Student Student { get; set; } = null!;
}
