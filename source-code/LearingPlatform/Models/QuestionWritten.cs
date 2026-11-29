using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("QuestionWritten")]
[Index("QuizLessonId", Name = "IX_QuestionWritten_QuizLessonId")]
[Index("QuizModuleId", Name = "IX_QuestionWritten_QuizModuleId")]
public partial class QuestionWritten
{
    [Key]
    [Column("written_question_id")]
    public int WrittenQuestionId { get; set; }

    [Column("question_text")]
    public string QuestionText { get; set; } = null!;

    [Column("marks", TypeName = "decimal(5, 2)")]
    public decimal Marks { get; set; }

    [Column("question_order")]
    public int QuestionOrder { get; set; }

    [Column("status")]
    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("quiz_module_id")]
    public int? QuizModuleId { get; set; }

    [Column("quiz_lesson_id")]
    public int? QuizLessonId { get; set; }

    [ForeignKey("QuizLessonId")]
    [InverseProperty("QuestionWrittens")]
    public virtual QuizLesson? QuizLesson { get; set; }

    [ForeignKey("QuizModuleId")]
    [InverseProperty("QuestionWrittens")]
    public virtual QuizModule? QuizModule { get; set; }
}
