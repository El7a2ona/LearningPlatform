using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("CourseReview")]
[Index("CourseId", Name = "IX_CourseReview_CourseId")]
[Index("StudentId", "CourseId", Name = "UQ_CourseReview_Student_Course", IsUnique = true)]
public partial class CourseReview
{
    [Key]
    [Column("review_id")]
    public int ReviewId { get; set; }

    [Column("rating_value")]
    public int RatingValue { get; set; }

    [Column("written_review")]
    public string? WrittenReview { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("course_id")]
    public int CourseId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("CourseReviews")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("CourseReviews")]
    public virtual Student Student { get; set; } = null!;
}
