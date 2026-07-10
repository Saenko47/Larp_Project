using Microsoft.EntityFrameworkCore;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(Id))]
    public class Tag
    {
        public int Id { get; set; }
        public string TagName { get; set; } = string.Empty;

        public List<MediaTag> Tags {get;set;} = new List<MediaTag>();
    }
}
