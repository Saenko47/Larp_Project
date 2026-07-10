using LarpProject.Models;

namespace LarpProject.DTOs
{
    public class PersonDTO
    {
        public int Id { get; set; }
      
        public string Nickname { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;

        public string Email { get; set; } = string.Empty;

        //Block of DTOs
        public List<ResourceDTO> Resources { get; set; } = new List<ResourceDTO>();
    }
}
