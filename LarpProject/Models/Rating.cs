using Microsoft.EntityFrameworkCore;
using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(Id))]
    public class Rating
    {
        public int Id { get; set; }

        public RatingSource RatingSource {get;set;}
        public float RatingOfMedia { get; set; }

        public List<MediaRating> Ratings {get;set;} = new List<MediaRating>();
    }
}
