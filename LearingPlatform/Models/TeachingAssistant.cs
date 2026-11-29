using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("TeachingAssistant")]
public partial class TeachingAssistant
{
    [Key]
    [Column("assistant_id")]
    public int AssistantId { get; set; }

    [Column("first_name")]
    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [Column("second_name")]
    [StringLength(50)]
    public string SecondName { get; set; } = null!;

    [Column("age")]
    public int? Age { get; set; }

    [Column("degree")]
    [StringLength(100)]
    public string? Degree { get; set; }

    [ForeignKey("AssistantId")]
    [InverseProperty("Assistants")]
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
