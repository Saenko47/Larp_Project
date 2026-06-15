using Microsoft.EntityFrameworkCore;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(MediaId), nameof(RatingId))]
    public class MediaRating
    {
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;

        public int RatingId { get; set; }
        public Rating Rating { get; set; } = null!;
    }
}
