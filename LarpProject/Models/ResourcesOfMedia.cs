using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    public class ResourcesOfMedia
    {
        public int Id { get; set; }
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;
        public MediaResourceType Type { get; set; }

        public string Path { get; set; } = string.Empty;

    }
}
