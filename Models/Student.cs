using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Models;

[Index(nameof(StudentCode), IsUnique = true)]
public class Student
{
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string StudentCode { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Admissionno { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Gender { get; set; } = string.Empty;

    [Required]
    public string Class { get; set; } = string.Empty;

    [Required]
    public string SchoolName { get; set; } = string.Empty;

    [Required]
    public string Board { get; set; } = string.Empty;

    [Required]
    public DateOnly Admissiondate { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation to ParentStudent
    public ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
    public ICollection<StudentBatch> StudentBatches { get; set; } = new List<StudentBatch>();
}   