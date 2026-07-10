using static LarpProject.Tools.Enums;

namespace LarpProject.Requests.CreationRequests
{
    public class ResourcesCreatingRequest
    {
        public ResourceSourceType ResourceSourceType { get; set; }
        public MediaResourceType Type { get; set; }

        public ResourceFormat Format { get; set; }

        public IFormFile? File { get; set; } = null;
    }
}
