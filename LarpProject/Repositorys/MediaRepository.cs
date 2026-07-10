using LarpProject.Data;
using LarpProject.DTOs;
using LarpProject.Interfaces;
using LarpProject.Mappers;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using LarpProject.Tools;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Transactions;
using static LarpProject.Tools.Enums;

namespace LarpProject.Repositorys
{
    public class MediaRepository: IMediaRepository
    {
        private readonly ApplicationDBContext context;

        private readonly IMediaGenreRepository mediaGenreRepository;
        private readonly IMediaRatingRepository mediaRatingRepository;
        private readonly IMediaTagRepository mediaTagRepository;
        private readonly IMediaResourcesRepository mediaResourcesRepository;

        public MediaRepository(ApplicationDBContext _context,IMediaGenreRepository mg, IMediaRatingRepository mr, IMediaTagRepository mt, IMediaResourcesRepository mrRes) 
        {
            this.context = _context;

            this.mediaGenreRepository = mg;
            this.mediaRatingRepository = mr;
            this.mediaTagRepository = mt;
            this.mediaResourcesRepository = mrRes;
        }

        public async Task<List<MediaCardDTO>> RecieveMediaCards(PageQuerry pq, FilterQuery fq) 
        {
            IQueryable<Media> query = context.Medias.DoFiltration(fq);
         
            return await query
                  .Select(MediaMapper.BaseMediaCardDto)
                  .DoPagination(pq)
                  .ToListAsync();
        }

        private async Task<int> AddNewMediaToDBAndGetId(MediaCreationRequest mq) 
        {
            var linkToNewMedia = new Media { Name = mq.Name, Description = mq.Description, Type = mq.Type };

            context.Medias.Add(linkToNewMedia);

            await context.SaveChangesAsync();

            return linkToNewMedia.Id;
        }

        public async Task<bool> CreteNewMediaCard(MediaCreationRequest mq) 
        {
            if (mq == null) return false;

            var isExist = await context.Medias.AnyAsync(m => m.Name.ToLower() == mq.Name.ToLower());
            if (isExist) throw new Exception("Already exist");

            using (var transaction = await context.Database.BeginTransactionAsync())
            {
                try
                {

                    var mediaId = await AddNewMediaToDBAndGetId(mq);

                    await mediaGenreRepository.AddToGenreToMedia(mediaId, mq.Genres, true);

                    await mediaRatingRepository.AddRatingsToMedia(mediaId, mq.Ratings, true);

                    await mediaTagRepository.AddToTagsToMedia(mediaId, mq.Tags, true);

                    await mediaResourcesRepository.AddResourcesToMedia(mediaId, mq.Resources);


                    await context.SaveChangesAsync();

                    await transaction.CommitAsync();
                    return true;
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
                catch (Exception ex) 
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }
         
        }

        public async Task ChangeUsersRatingOfMedia(Media media, float newRating)
        {
            if (media == null) throw new Exception("Theres no media");


            int newCountOfRatings = media.Reviews.Count;

            if (newCountOfRatings == 1)
            {

                media.UsersRating = newRating;
            }
            else
            {

                int oldCountOfRatings = newCountOfRatings - 1;


                media.UsersRating = ((media.UsersRating * oldCountOfRatings) + newRating) / newCountOfRatings;
            }
        }
    }
}
