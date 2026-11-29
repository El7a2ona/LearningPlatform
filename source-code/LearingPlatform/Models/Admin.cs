using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("Admin")]
public partial class Admin
{
    [Key]
    [Column("admin_id")]
    public int AdminId { get; set; }

    [Column("first_name")]
    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [Column("second_name")]
    [StringLength(50)]
    public string SecondName { get; set; } = null!;

    [Column("age")]
    public int? Age { get; set; }

    [Column("date_joined")]
    public DateOnly DateJoined { get; set; }

    [InverseProperty("ResolvedByAdmin")]
    public virtual ICollection<FeedbackTicket> FeedbackTickets { get; set; } = new List<FeedbackTicket>();
}
