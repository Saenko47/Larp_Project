using LarpProject.Models;
using static LarpProject.Tools.Enums;

namespace LarpProject.DTOs
{
    public class MediaCardDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MediaType Type { get; set; }
        public DateTime DateOfPublishing { get; set; } = DateTime.UtcNow;
        public float UsersRating { get; set; } = 0;

        public ResourcesOfMedia Photo { get; set; } = null!;

        public List<MediaRating> Ratings { get; set; } = new List<MediaRating>();
        public List<MediaTag> Tags { get; set; } = new List<MediaTag>();
        public List<MediaGenre> Genres { get; set; } = new List<MediaGenre>();
    }
}
