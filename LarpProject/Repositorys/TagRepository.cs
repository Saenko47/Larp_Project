using LarpProject.Data;
using LarpProject.Models;
using LarpProject.Tools;
using Microsoft.EntityFrameworkCore;

namespace LarpProject.Repositorys
{
    public class TagRepository
    {
        private readonly ApplicationDBContext context;

        public TagRepository(ApplicationDBContext context)
        {
            this.context = context;
        }

        public async Task CreateTag(string tagName) 
        {
            if (tagName == null || string.IsNullOrEmpty(tagName)) throw new Exception("Empty tagName");
            if (await context.Tags.IsAlreadyExistThisTag(tagName)) throw new Exception($"{tagName} - aldready exist");

            var newTag = new Tag() { TagName = tagName };
           context.Tags.Add(newTag);
            await context.SaveChangesAsync();

        }
        public async Task CreateTags(List<string> tagNames)
        {
            if (tagNames == null || tagNames.Count == 0)
            {
                throw new Exception("Empty tagNames");
            }

            List<string> tagsToCreate = await context.Tags.TagsToCreate(tagNames);

            if (!tagsToCreate.Any()) return;

            var newTags = tagsToCreate.Select(n => new Tag { TagName = n }).ToList();
            context.Tags.AddRange(newTags);
            await context.SaveChangesAsync();

            
        }
       
    }
}
