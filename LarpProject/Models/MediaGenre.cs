using Microsoft.EntityFrameworkCore;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(MediaId),nameof(GenreId)) ]
    public class MediaGenre
    {
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;

        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
    }
}
