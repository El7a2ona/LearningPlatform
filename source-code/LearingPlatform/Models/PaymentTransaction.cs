using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("PaymentTransaction")]
[Index("CourseId", Name = "IX_Payment_CourseId")]
[Index("StudentId", Name = "IX_Payment_StudentId")]
[Index("TeacherId", Name = "IX_Payment_TeacherId")]
public partial class PaymentTransaction
{
    [Key]
    [Column("payment_id")]
    public int PaymentId { get; set; }

    [Column("amount", TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("hold_expires")]
    public DateTime? HoldExpires { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("course_id")]
    public int CourseId { get; set; }

    [Column("teacher_id")]
    public int TeacherId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("PaymentTransactions")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("PaymentTransactions")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("TeacherId")]
    [InverseProperty("PaymentTransactions")]
    public virtual Teacher Teacher { get; set; } = null!;
}
