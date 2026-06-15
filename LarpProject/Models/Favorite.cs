using Microsoft.EntityFrameworkCore;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(MediaId), nameof(PersonId))]
    public class Favorite
    {
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;
        public int PersonId { get;set; }
        public Person Person { get; set; } = null!;

        public DateTime AddedAt { get; set; }

    }
}
