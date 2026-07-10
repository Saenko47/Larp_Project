using LarpProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LarpProject.Tools
{
    public static class TagExpression
    {
        public static Expression<Func<Tag, bool>> HasTag(string tagName) 
            => tag => tag.TagName == tagName;

        

        public static async Task<bool> IsAlreadyExistThisTag(this IQueryable<Tag> tags, string tagName) 
        {
            return await tags.AnyAsync(HasTag(tagName));
        }
        public static async Task<List<string>> TagsToCreate(this IQueryable<Tag> tags, List<string> tagNames) 
        {
            var uniqueInputNames = tagNames.Distinct().ToList();

            var existingTags = (await tags
                .Where(t => uniqueInputNames.Contains(t.TagName))
                .Select(t => t.TagName)
                .ToListAsync())
                .ToHashSet();

            var tagsToCreate = tagNames
                .Where(t => !existingTags.Contains(t))
                .ToList();

           return tagsToCreate;
        }
    
    }
}
