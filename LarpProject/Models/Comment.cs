namespace LarpProject.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public string TextOfComment { get; set; } = null!;
        public int Likes { get; set; } = 0;
        public int Dislikes { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;

    }
}
