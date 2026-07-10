namespace LarpProject.Requests.RedactRequest
{
    public class RedactCommentRequest
    {
        public int CommentId { get; set; }
        public string CommentText { get; set; } = null!;
    }
}
