using static LarpProject.Tools.Enums;

namespace LarpProject.Models
{
    public class ResourcesOfPerson
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public PersonResourceType Type {get;set;}
        public string Path { get; set; } = string.Empty;


    }
}
