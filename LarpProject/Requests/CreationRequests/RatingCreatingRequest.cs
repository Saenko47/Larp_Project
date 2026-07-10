using static LarpProject.Tools.Enums;

namespace LarpProject.Requests.CreationRequests
{
    public class RatingCreatingRequest
    {
        public RatingSource RatingSource { get; set; }
        public float RatingOfMedia { get; set; }
    }
}
