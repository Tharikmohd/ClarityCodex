namespace Claritycodex.Models
{
    public class Fee
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string FeeTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}