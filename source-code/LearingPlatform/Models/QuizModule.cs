using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("QuizModule")]
[Index("ModuleId", Name = "UQ_QuizModule_Per_Module", IsUnique = true)]
public partial class QuizModule
{
    [Key]
    [Column("quiz_module_id")]
    public int QuizModuleId { get; set; }

    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column("total_marks", TypeName = "decimal(5, 2)")]
    public decimal TotalMarks { get; set; }

    [Column("quiz_order")]
    public int QuizOrder { get; set; }

    [Column("module_id")]
    public int ModuleId { get; set; }

    [InverseProperty("QuizModule")]
    public virtual ICollection<Mcq> Mcqs { get; set; } = new List<Mcq>();

    [ForeignKey("ModuleId")]
    [InverseProperty("QuizModule")]
    public virtual Module Module { get; set; } = null!;

    [InverseProperty("QuizModule")]
    public virtual ICollection<QuestionWritten> QuestionWrittens { get; set; } = new List<QuestionWritten>();

    [InverseProperty("QuizModule")]
    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
}
