namespace LarpProject.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int MediaId { get; set; }
        public Media Media { get; set; } = null!;
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public string TextOfComment { get; set; } = string.Empty;
        public int Likes { get; set; }
        public int Dislikes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;

    }
}
