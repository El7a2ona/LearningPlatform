using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearingPlatform.Models;

[Table("Guardian")]
public partial class Guardian
{
    [Key]
    [Column("guardian_id")]
    public int GuardianId { get; set; }

    [Column("first_name")]
    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [Column("second_name")]
    [StringLength(50)]
    public string SecondName { get; set; } = null!;

    [InverseProperty("Guardian")]
    public virtual ICollection<Student> StudentsNavigation { get; set; } = new List<Student>();

    [ForeignKey("GuardianId")]
    [InverseProperty("Guardians")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
