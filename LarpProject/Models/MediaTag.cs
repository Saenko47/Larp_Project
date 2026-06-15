using Microsoft.EntityFrameworkCore;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(MediaId), nameof(TagId))]
    public class MediaTag
    {
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;

        public int TagId { get; set; }
        public Tag Tag { get; set; } = null!;

    }
}
