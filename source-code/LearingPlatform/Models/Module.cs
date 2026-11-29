using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Index("CourseId", Name = "IX_Modules_CourseId")]
public partial class Module
{
    [Key]
    [Column("module_id")]
    public int ModuleId { get; set; }

    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }

    [Column("module_order")]
    public int ModuleOrder { get; set; }

    [Column("release_type")]
    [StringLength(50)]
    public string ReleaseType { get; set; } = null!;

    [Column("course_id")]
    public int CourseId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("Modules")]
    public virtual Course Course { get; set; } = null!;

    [InverseProperty("Module")]
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    [InverseProperty("Module")]
    public virtual QuizModule? QuizModule { get; set; }
}
