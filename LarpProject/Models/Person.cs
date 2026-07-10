using LarpProject.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(Id))]
    public class Person
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Nickname { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
        
        public string Email { get; set; } = string.Empty;

        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<Favorite> Favorites { get; set; } = new List<Favorite>();
        public List<Comment> Comments {get;set;} =  new List<Comment>();   
        public List<ResourcesOfPerson> Resources { get; set; } = new List<ResourcesOfPerson>();


    }
}
