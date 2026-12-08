namespace Claritycodex.Models;

public class ParentStudent
{
    public int ParentId { get; set; }

    public int StudentId { get; set; }

    // Navigation to Parent
    public Parent Parent { get; set; } = null!;

    // Navigation to Student
    public Student Student { get; set; } = null!;
}