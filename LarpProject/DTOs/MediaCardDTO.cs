using LarpProject.Models;
using static LarpProject.Tools.Enums;

namespace LarpProject.DTOs
{
    public class MediaCardDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public MediaType Type { get; set; }
        public DateTime DateOfPublishing { get; set; } = DateTime.UtcNow;
        public float UsersRating { get; set; } = 0;

        public ResourceDTO Photo { get; set; } = null!;

        public List<RatingDTO> Ratings { get; set; } = new List<RatingDTO>();
        public List<TagDTO> Tags { get; set; } = new List<TagDTO>();
        public List<GenreDTO> Genres { get; set; } = new List<GenreDTO>();
    }
}
