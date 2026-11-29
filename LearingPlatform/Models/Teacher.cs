using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

public partial class Teacher
{
    [Key]
    [Column("teacher_id")]
    public int TeacherId { get; set; }

    [Column("first_name")]
    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [Column("second_name")]
    [StringLength(50)]
    public string SecondName { get; set; } = null!;

    [Column("age")]
    public int? Age { get; set; }

    [Column("experience_year")]
    public int? ExperienceYear { get; set; }

    [Column("degree")]
    [StringLength(100)]
    public string? Degree { get; set; }

    [Column("school")]
    [StringLength(100)]
    public string? School { get; set; }

    [InverseProperty("Teacher")]
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    [InverseProperty("SubmitterTeacher")]
    public virtual ICollection<FeedbackTicket> FeedbackTickets { get; set; } = new List<FeedbackTicket>();

    [InverseProperty("Teacher")]
    public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();
}
