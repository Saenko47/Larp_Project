using static LarpProject.Tools.Enums;

namespace LarpProject.DTOs
{
    public class RatingDTO
    {
        public int Id { get; set; }

        public RatingSource RatingSource { get; set; }
        public float RatingOfMedia { get; set; }

    }
}
