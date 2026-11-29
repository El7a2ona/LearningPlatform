using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("FeedbackTicket")]
public partial class FeedbackTicket
{
    [Key]
    [Column("ticket_id")]
    public int TicketId { get; set; }

    [Column("target_role")]
    [StringLength(50)]
    public string TargetRole { get; set; } = null!;

    [Column("type")]
    [StringLength(50)]
    public string Type { get; set; } = null!;

    [Column("description")]
    public string Description { get; set; } = null!;

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("submitter_student_id")]
    public int? SubmitterStudentId { get; set; }

    [Column("submitter_teacher_id")]
    public int? SubmitterTeacherId { get; set; }

    [Column("resolved_by_admin_id")]
    public int? ResolvedByAdminId { get; set; }

    [ForeignKey("ResolvedByAdminId")]
    [InverseProperty("FeedbackTickets")]
    public virtual Admin? ResolvedByAdmin { get; set; }

    [ForeignKey("SubmitterStudentId")]
    [InverseProperty("FeedbackTickets")]
    public virtual Student? SubmitterStudent { get; set; }

    [ForeignKey("SubmitterTeacherId")]
    [InverseProperty("FeedbackTickets")]
    public virtual Teacher? SubmitterTeacher { get; set; }
}
