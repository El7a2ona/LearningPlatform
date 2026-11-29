using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Index("TeacherId", Name = "IX_Courses_TeacherId")]
public partial class Course
{
    [Key]
    [Column("course_id")]
    public int CourseId { get; set; }

    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }

    [Column("grade")]
    [StringLength(50)]
    public string Grade { get; set; } = null!;

    [Column("url_image")]
    [StringLength(500)]
    public string? UrlImage { get; set; }

    [Column("term")]
    [StringLength(50)]
    public string Term { get; set; } = null!;

    [Column("price", TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("life_cycle_start_date")]
    public DateTime? LifeCycleStartDate { get; set; }

    [Column("isMandatory")]
    public bool IsMandatory { get; set; }

    [Column("teacher_id")]
    public int TeacherId { get; set; }

    [InverseProperty("Course")]
    public virtual ICollection<CourseReview> CourseReviews { get; set; } = new List<CourseReview>();

    [InverseProperty("Course")]
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [InverseProperty("Course")]
    public virtual ICollection<Module> Modules { get; set; } = new List<Module>();

    [InverseProperty("Course")]
    public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();

    [ForeignKey("TeacherId")]
    [InverseProperty("Courses")]
    public virtual Teacher Teacher { get; set; } = null!;

    [ForeignKey("CourseId")]
    [InverseProperty("Courses")]
    public virtual ICollection<TeachingAssistant> Assistants { get; set; } = new List<TeachingAssistant>();
}
