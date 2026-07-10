using LarpProject.Data;
using LarpProject.Interfaces;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using LarpProject.Requests.RedactRequest;
using LarpProject.Tools;
using Microsoft.EntityFrameworkCore;

namespace LarpProject.Repositorys
{
    public class ResourcesOfPersonRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IResourcesSaveService resourcesSaveService;

        public ResourcesOfPersonRepository(ApplicationDBContext context, IResourcesSaveService rep)
        {
            this.context = context;
            this.resourcesSaveService = rep;
        }


        public async Task AddResourcesToPerson(int personId, List<ResourcesCreatingRequest> req)
        {
            if (req == null) throw new Exception("Request is null");

            var person = await context.Persons.Include(p => p.Resources).FirstOrDefaultAsync(p => p.Id == personId);
            if (person == null) throw new Exception("Theres no such person");

            if (person.CheckForDuplicatePersonResource(req)) throw new Exception("Duplicate resources found in the request");
            
            using (var transaction = await context.Database.BeginTransactionAsync())
            {
                try
                {
                    foreach (var resource in req)
                    {
                        var path = await resourcesSaveService.AddResourcesToMedia(personId, resource);
                        var newResource = new ResourcesOfPerson
                        {
                            PersonId = personId,
                            Type = resource.Type,
                            Path = path,
                        };
                        person.Resources.Add(newResource);
                    }
                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    // Will delete the files that were saved to the file system if the database update fails

                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    // Will delete the files that were saved to the file system if the database update fails

                }
            }

        }
    }
}
