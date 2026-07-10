using LarpProject.Models;
using static LarpProject.Tools.Enums;

namespace LarpProject.Requests.CreationRequests
{
    public class MediaCreationRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MediaType Type { get; set; }


        public List<string> Tags { get; set; } = new List<string>();
        public List<string> Genres { get; set; } = new List<string>();

        public List<RatingCreatingRequest> Ratings { get; set; } = new List<RatingCreatingRequest>();
        public List<ResourcesCreatingRequest> Resources { get; set; } = new List<ResourcesCreatingRequest>();

    }
}
