using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("AssignmentSubmission")]
[Index("AssignmentId", Name = "IX_AssignmentSubmission_AssignmentId")]
[Index("StudentId", Name = "IX_AssignmentSubmission_StudentId")]
public partial class AssignmentSubmission
{
    [Key]
    [Column("submission_id")]
    public int SubmissionId { get; set; }

    [Column("grade", TypeName = "decimal(5, 2)")]
    public decimal? Grade { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("submission_content_url")]
    [StringLength(2048)]
    public string SubmissionContentUrl { get; set; } = null!;

    [Column("submitted_at")]
    public DateTime SubmittedAt { get; set; }

    [Column("feedback")]
    public string? Feedback { get; set; }

    [Column("graded_at")]
    public DateTime? GradedAt { get; set; }

    [Column("assignment_id")]
    public int AssignmentId { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [ForeignKey("AssignmentId")]
    [InverseProperty("AssignmentSubmissions")]
    public virtual Assignment Assignment { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("AssignmentSubmissions")]
    public virtual Student Student { get; set; } = null!;
}
