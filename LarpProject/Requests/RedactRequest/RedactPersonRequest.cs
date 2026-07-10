using LarpProject.Requests.CreationRequests;

namespace LarpProject.Requests.RedactRequest
{
    public class RedactPersonRequest
    {
        public int Id { get; set; }
        public string? Login { get; set; } = null;
        public string? Password { get; set; } = null;
        public string? Nickname { get; set; } = null;
        public string? Email { get; set; } = null;
        public List<ResourcesCreatingRequest> ResourcesCreatingRequests { get; set; } = new List<ResourcesCreatingRequest>();
    }
}
