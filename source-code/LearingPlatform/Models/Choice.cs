using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Index("McqId", "ChoiceOrder", Name = "UQ_Choices_Order", IsUnique = true)]
public partial class Choice
{
    [Key]
    [Column("choice_id")]
    public int ChoiceId { get; set; }

    [Column("choice_text")]
    [StringLength(500)]
    public string ChoiceText { get; set; } = null!;

    [Column("choice_order")]
    public int ChoiceOrder { get; set; }

    [Column("is_correct")]
    public bool IsCorrect { get; set; }

    [Column("mcq_id")]
    public int McqId { get; set; }

    [ForeignKey("McqId")]
    [InverseProperty("Choices")]
    public virtual Mcq Mcq { get; set; } = null!;
}
