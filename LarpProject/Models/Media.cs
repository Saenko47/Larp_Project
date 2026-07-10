using LarpProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(Id))]
    public class Media
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; }= string.Empty;
        public MediaType Type { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
        public DateTime DateOfPublishing { get; set; } = DateTime.UtcNow;
        public float UsersRating { get; set; } = 0; 

        public List<MediaRating> Ratings {get;set;} = new List<MediaRating>();
        public List<MediaTag> Tags {get;set;} = new List<MediaTag>();
        public List<MediaGenre> Genres {get;set;} = new List<MediaGenre>();

        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<Favorite> Favorites { get; set; } = new List<Favorite>();
        public List<Comment> Comments { get; set; } =  new List<Comment>();

        public List<ResourcesOfMedia> Resources { get; set; } = new List<ResourcesOfMedia>();
    }


}

