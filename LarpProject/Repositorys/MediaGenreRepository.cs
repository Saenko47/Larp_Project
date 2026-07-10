using LarpProject.Data;
using LarpProject.Models;
using Microsoft.EntityFrameworkCore;
using static LarpProject.Tools.Enums;

namespace LarpProject.Repositorys
{
    public class MediaGenreRepository
    {
        private readonly ApplicationDBContext context;

        public MediaGenreRepository(ApplicationDBContext context)
        {
            this.context = context;
        }
        public async Task AddToGenreToMedia(int mediaId, List<string> genres, bool SaveMode)
        {
            if (genres == null || genres.Count == 0) return;

            var media = await context.Medias.Include(m => m.Genres).ThenInclude(mg => mg.Genre).FirstOrDefaultAsync(m => m.Id == mediaId);

            if(media == null) return;

            var uniqueGenres = genres.Distinct().ToList();

            var genresFromDb = await context.Genres
            .Where(t => uniqueGenres.Contains(t.GenreName))
            .ToListAsync();

            var alreadyExistingTagIds = media.Genres.Select(mt => mt.GenreId).ToHashSet();

            var genresToBind = genresFromDb
                .Where(t => !alreadyExistingTagIds.Contains(t.Id))
                .ToList();

            if (genresToBind.Count == 0) return;

            var newMediaTags = genresToBind.Select(t => new MediaGenre { GenreId = t.Id, MediaId = media.Id }).ToList();

            context.MediaGenres.AddRange(newMediaTags);

            if(SaveMode) await context.SaveChangesAsync();
           
        }

        public async Task RemoveGenreFromMedia(int mediaId, List<string> genreToDelete)
        {
            if (genreToDelete == null) return;

            var media = await context.Medias.Include(m => m.Genres).ThenInclude(mg => mg.Genre).FirstOrDefaultAsync(m => m.Id == mediaId);
            if (media == null) return;

            var linksToRemove = await context.MediaGenres.Where(mt => mt.MediaId == media.Id && genreToDelete.Contains(mt.Genre.GenreName)).ToListAsync();

            if (linksToRemove.Count == 0) return;


            context.MediaGenres.RemoveRange(linksToRemove);

            await context.SaveChangesAsync();
        }

    }
}
