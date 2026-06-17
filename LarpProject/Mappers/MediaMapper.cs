using LarpProject.DTOs;
using LarpProject.Models;
using LarpProject.Tools;
using System.Linq.Expressions;
using static LarpProject.Tools.Enums;

namespace LarpProject.Mappers
{
    public static class MediaMapper
    {
        public static Expression<Func<Media, MediaCardDTO>> ToMediaCardDto => media => new MediaCardDTO
        {
            Id = media.Id,
            Name = media.Name,
            Genres = media.Genres,
            Ratings = media.Ratings,
            Description = media.Description,
            DateOfPublishing = media.DateOfPublishing,
            UsersRating = media.UsersRating,
            Tags = media.Tags,
            // SQL прекрасно поймет этот FirstOrDefault здесь
            Photo = media.Resources.FirstOrDefault(r => r.Type == MediaResourceType.Poster)
        };
    }
}
