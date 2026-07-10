using LarpProject.Models;

namespace LarpProject.DTOs
{
    public class CommentDTO
    {
       public int Id { get; set; }
     
        public int PersonId { get; set; }
        public string PersonName { get; set; } = null!;
        public string TextOfComment { get; set; } = null!;
        public int Likes { get; set; } = 0;
        public int Dislikes { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
    }
}
