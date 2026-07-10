using LarpProject.DTOs;
using LarpProject.Models;
using LarpProject.Tools;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using static LarpProject.Tools.Enums;

namespace LarpProject.Mappers
{
    public static class MediaMapper
    {
        public static Expression<Func<Media, MediaCardDTO>> BaseMediaCardDto => media => new MediaCardDTO
        {
            Id = media.Id,
            Name = media.Name,
            DateOfPublishing = media.DateOfPublishing,
            UsersRating = media.UsersRating,

           
            Photo = media.Resources
          .Where(r => r.Type == MediaResourceType.Poster)
          .Select(r => new ResourceDTO { Id = r.Id, Path = r.Path })
          .FirstOrDefault(),

           
            Genres = media.Genres
          .Select(mg => mg.Genre)
          .Select(g => new GenreDTO { Id = g.Id, Name = g.GenreName })
          .ToList(),

            Tags = media.Tags
          .Select(mt => mt.Tag)
          .Select(t => new TagDTO { Id = t.Id, Name = t.TagName })
          .ToList(),

            Ratings = media.Ratings
          .Select(mr => mr.Rating)
          .Select(r => new RatingDTO { Id = r.Id, RatingOfMedia = r.RatingOfMedia, RatingSource = r.RatingSource })
          .ToList()
        };

      
    }
}
