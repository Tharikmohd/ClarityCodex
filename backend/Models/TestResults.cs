using Claritycodex.Enums;

namespace Claritycodex.Models
{
    public class TestResults
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int TestId { get; set; }
        public Test Test { get; set; } = null!;

        public double Marks { get; set; }

        public Grade Grade { get; set; }
    }
}