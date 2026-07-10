namespace LarpProject.Requests.CreationRequests
{
    public class CommentCreateRequest
    {
        public int MediaId { get; set; }
        public int PersonId { get; set; }
        public string Text { get; set; } = null!;




    }
}
