using LarpProject.Data;
using LarpProject.Interfaces;
using LarpProject.Models;
using Microsoft.EntityFrameworkCore;

namespace LarpProject.Repositorys
{
    public class MediaTagRepository
    {
        private readonly ApplicationDBContext context;
        private readonly ITagRepository tagRepo;
        public MediaTagRepository(ApplicationDBContext context, ITagRepository tagRepo)
        {
            this.context = context;
            this.tagRepo = tagRepo;
        }
        public async Task AddToTagsToMedia(int mediaId,List<string> tags, bool SaveMode) 
        {
            if(tags == null) return;

            var media = await context.Medias.Include(m => m.Tags).ThenInclude(mt => mt.Tag).FirstOrDefaultAsync(m => m.Id == mediaId);

            if(media == null) return;

            await tagRepo.CreateTags(tags);

            var uniqueTags = tags.Distinct().ToList();

            var tagsFromDb = await context.Tags
            .Where(t => uniqueTags.Contains(t.TagName))
            .ToListAsync();

            var alreadyExistingTagIds = media.Tags.Select(mt => mt.TagId).ToHashSet();

            var tagsToBind = tagsFromDb
                .Where(t => !alreadyExistingTagIds.Contains(t.Id))
                .ToList();

            if (tagsToBind.Count == 0) return;

            var newMediaTags = tagsToBind.Select(t => new MediaTag { TagId = t.Id, MediaId = media.Id }).ToList();

            context.MediaTags.AddRange(newMediaTags);

            if(SaveMode) await context.SaveChangesAsync();
            
        }

        public async Task RemoveTagsFromMedia(int mediaId, List<string> tagToDelete) 
        {
            if (tagToDelete == null) return;

            var media = await context.Medias.Include(m => m.Tags).ThenInclude(mt => mt.Tag).FirstOrDefaultAsync(m => m.Id == mediaId);

            if (media == null) return;


            var linksToRemove = await context.MediaTags.Where(mt => mt.MediaId == media.Id && tagToDelete.Contains(mt.Tag.TagName)).ToListAsync();

            if (linksToRemove.Count == 0) return;

           
            context.MediaTags.RemoveRange(linksToRemove);

            await context.SaveChangesAsync();
        }
    }
}
