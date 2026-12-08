using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Models;

[Index(nameof(ParentCode), IsUnique = true)]
public class Parent
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(10)]
    public string ParentCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Mobileno { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation to User
    public User User { get; set; } = null!;

    // Navigation to ParentStudent
    public ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
}