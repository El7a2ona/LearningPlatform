using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("Enrollment")]
[Index("CourseId", Name = "IX_Enrollment_CourseId")]
[Index("StudentId", "CourseId", Name = "UQ_Enrollment_Student_Course", IsUnique = true)]
public partial class Enrollment
{
    [Key]
    [Column("enrollment_id")]
    public int EnrollmentId { get; set; }

    [Column("date")]
    public DateTime Date { get; set; }

    [Column("access_status")]
    [StringLength(50)]
    public string AccessStatus { get; set; } = null!;

    [Column("enrollment_type")]
    [StringLength(50)]
    public string EnrollmentType { get; set; } = null!;

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("course_id")]
    public int CourseId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("Enrollments")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("Enrollments")]
    public virtual Student Student { get; set; } = null!;
}
