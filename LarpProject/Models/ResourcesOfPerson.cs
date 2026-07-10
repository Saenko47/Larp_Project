using LarpProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    [PrimaryKey(nameof(Id))]
    public class ResourcesOfPerson
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public MediaResourceType Type {get;set;}
        public string Path { get; set; } = string.Empty;


    }
}
