using LarpProject.Data;
using LarpProject.DTOs;
using LarpProject.Interfaces;
using LarpProject.Mappers;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using LarpProject.Requests.RedactRequest;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace LarpProject.Repositorys
{
    public class PersonRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMediaResourcesRepository mediaResourcesRepository;

        public PersonRepository(ApplicationDBContext context, IMediaResourcesRepository resourcesSaveService)
        {
            this.context = context;
            this.mediaResourcesRepository = resourcesSaveService;
        }

        public async Task<PersonDTO> GetPersonById(int personId)
        {
            var personDto = await context.Persons
          .Where(p => p.Id == personId)
          .Select(PersonMapper.PersonToDTO)
          .FirstOrDefaultAsync();

            if (personDto == null) throw new Exception("there no such person");

            return personDto;
        }

        public async Task CreatePerson(PersonCreateRequest req)
        {
            if (context.Persons.Any(p => p.Login == req.Login)) throw new Exception("Login is already taken");

            //string hashPassword = hashPassword.DoHashPassword(req.Password);

            var newPerson = new Person { Login = req.Login, /*PasswordHash = hashPassword,*/ Nickname = req.Nickname, Email = req.Email };
            context.Persons.Add(newPerson);

            await context.SaveChangesAsync();
        }
        public async Task UpdatePerson(RedactPersonRequest req)
        {
            var person = await context.Persons.FindAsync(req.Id);
            if (person == null) throw new Exception("there no such person");
            if (req.Login != null) person.Login = req.Login;
            if (req.Nickname != null) person.Nickname = req.Nickname;
            if (req.Email != null) person.Email = req.Email;
            await context.SaveChangesAsync();
        }
    }
}
