namespace LarpProject.Requests.RedactRequest
{
    public class RedactReviewRequest
    {
        public int Id { get; set; }
        public float Rating { get; set; } = -1;
        public string? TextOfReview { get; set; } = null; 
    }
}
