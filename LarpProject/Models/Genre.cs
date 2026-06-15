using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public GenreType Type { get; set; }

        public List<MediaGenre> Genres { get; set; } = new List<MediaGenre>();
    }
}
