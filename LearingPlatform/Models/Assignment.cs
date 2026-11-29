using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("Assignment")]
[Index("LessonId", Name = "IX_Assignment_LessonId")]
public partial class Assignment
{
    [Key]
    [Column("assignment_id")]
    public int AssignmentId { get; set; }

    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column("instructions")]
    public string? Instructions { get; set; }

    [Column("max_grade", TypeName = "decimal(5, 2)")]
    public decimal MaxGrade { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("lesson_id")]
    public int LessonId { get; set; }

    [InverseProperty("Assignment")]
    public virtual ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; } = new List<AssignmentSubmission>();

    [ForeignKey("LessonId")]
    [InverseProperty("Assignments")]
    public virtual Lesson Lesson { get; set; } = null!;
}
