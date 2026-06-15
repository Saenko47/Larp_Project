namespace LarpProject.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public float Rating { get; set; }
        public string TextOfReview { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


    }
}
