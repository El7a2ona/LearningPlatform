using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("MCQ")]
[Index("QuizLessonId", Name = "IX_MCQ_QuizLessonId")]
[Index("QuizModuleId", Name = "IX_MCQ_QuizModuleId")]
public partial class Mcq
{
    [Key]
    [Column("mcq_id")]
    public int McqId { get; set; }

    [Column("question_text")]
    public string QuestionText { get; set; } = null!;

    [Column("marks", TypeName = "decimal(5, 2)")]
    public decimal Marks { get; set; }

    [Column("question_order")]
    public int QuestionOrder { get; set; }

    [Column("quiz_module_id")]
    public int? QuizModuleId { get; set; }

    [Column("quiz_lesson_id")]
    public int? QuizLessonId { get; set; }

    [InverseProperty("Mcq")]
    public virtual ICollection<Choice> Choices { get; set; } = new List<Choice>();

    [ForeignKey("QuizLessonId")]
    [InverseProperty("Mcqs")]
    public virtual QuizLesson? QuizLesson { get; set; }

    [ForeignKey("QuizModuleId")]
    [InverseProperty("Mcqs")]
    public virtual QuizModule? QuizModule { get; set; }
}
