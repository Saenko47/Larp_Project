using Microsoft.EntityFrameworkCore;
using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(Id))]
    public class Genre
    {
        public int Id { get; set; }
        public string GenreName { get; set; } = null!;

        public List<MediaGenre> Genres { get; set; } = new List<MediaGenre>();
    }
}
