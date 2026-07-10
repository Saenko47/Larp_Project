using LarpProject.Models;

namespace LarpProject.Requests.CreationRequests
{
    public class ReviewCreateRequest
    {
        public int MediaId { get; set; }      
        public int PersonId { get; set; }
        public float Rating { get; set; }
        public string TextOfReview { get; set; } = string.Empty;
     
    }
}
