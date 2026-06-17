using LarpProject.Data;
using LarpProject.DTOs;
using LarpProject.Interfaces;
using LarpProject.Mappers;
using LarpProject.Models;
using LarpProject.Tools;
using Microsoft.EntityFrameworkCore;
using static LarpProject.Tools.Enums;

namespace LarpProject.Repositorys
{
    public class MediaRepository: IMediaRepository
    {
        private readonly ApplicationDBContext context;

        public MediaRepository(ApplicationDBContext _context) 
        {
            this.context = _context;
        }

        public async Task<List<MediaCardDTO>> RecieveMediaCards(PageQuerry pq, FilterQuery fq) 
        {
            IQueryable<Media> query = context.Medias;

            if (fq.Genres != null) 
            {
                query = query.Where(FilterMedia.HasGenres(fq.Genres));
            }
            if (fq.Tags != null) 
            {
                query = query.Where(FilterMedia.HasTags(fq.Tags));
            }
            if (fq.MaxRating.HasValue) 
            {
                query = query.Where(FilterMedia.HasHigherRating(fq.MaxRating.Value));
            }
            if (fq.MinRating.HasValue)
            {
                query = query.Where(FilterMedia.HasLowerRating(fq.MinRating.Value));
            }
            return await query
                  .Select(MediaMapper.ToMediaCardDto)
                  .DoPagination(pq)
                  .ToListAsync();
        }
      

    }
}
