using LarpProject.DTOs;
using LarpProject.Models;
using System.Linq.Expressions;

namespace LarpProject.Mappers
{
    public class PersonMapper
    {
        public static Expression<Func<Person, PersonDTO>> PersonToDTO =>  person => new PersonDTO
        {
            Id = person.Id,
            Nickname = person.Nickname,
            CreatedAt = person.CreatedAt,
            UpdatedAt = person.UpdatedAt,
            Email = person.Email,
            Resources = person.Resources.Select(r => new ResourceDTO
            {
                Id = r.Id,
                Path = r.Path
            }).ToList()
        };



    }
}
