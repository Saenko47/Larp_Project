using LarpProject.Data;
using LarpProject.Interfaces;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using LarpProject.Tools;
using Microsoft.EntityFrameworkCore;
using static LarpProject.Tools.Enums;

namespace LarpProject.Repositorys
{
    public class MediaRatingRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IRatingRepository ratingRepo;

        public MediaRatingRepository(ApplicationDBContext context, IRatingRepository ratingRepository) 
        {
            this.context = context;
            this.ratingRepo = ratingRepository;
        }

        public async Task AddRatingsToMedia(int mediaId, List<RatingCreatingRequest> ratings, bool SaveMode) 
        {
            if (ratings == null) return;

            var media = await context.Medias
            .Include(m => m.Ratings)
                .ThenInclude(mr => mr.Rating) 
            .FirstOrDefaultAsync(m => m.Id == mediaId);

            if (media == null) throw new Exception("Медиа не найдено");

            List<RatingCreatingRequest> filteredRatings = media.CheckForDuplicates(ratings);

            if (filteredRatings.Count == 0) return;

            List<int> newRatingIds = await ratingRepo.CreateRatings(filteredRatings);

            var newRatingMedia = newRatingIds.Select(ri => new MediaRating { MediaId = mediaId, RatingId = ri });

            context.MediaRatings.AddRange(newRatingMedia);

            if (SaveMode) await context.SaveChangesAsync();
           
        }
        public async Task RemoveRatingFromMedia(int mediaId, RatingSource sourceToDelete) 
        {
            if (sourceToDelete == null) return;

            var mediaRatingLink = await context.MediaRatings.Include(mr => mr.Rating)
                .FirstOrDefaultAsync(mr => mr.MediaId == mediaId && mr.Rating.RatingSource == sourceToDelete);

            if (mediaRatingLink == null) return;

            context.MediaRatings.Remove(mediaRatingLink);

            if (mediaRatingLink.Rating != null)
            {
                context.Ratings.Remove(mediaRatingLink.Rating);
            }

            await context.SaveChangesAsync();



        }

    }
}
