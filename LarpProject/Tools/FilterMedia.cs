using LarpProject.Models;
using System.Linq.Expressions;
using static LarpProject.Tools.Enums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LarpProject.Tools
{
    public static class FilterMedia
    {
        public static Expression<Func<Media, bool>> HasGenres(List<string> genresNames)
            => media => genresNames.All(targetName => media.Genres.Any(mg => mg.Genre.GenreName == targetName));

        public static Expression<Func<Media, bool>> HasTags(List<string> tags) =>
            media => tags.All(targetTag => media.Tags.Any(mt => mt.Tag.TagName == targetTag));

        public static Expression<Func<Media, bool>> HasHigherRating(float? Rating) =>
            media => media.UsersRating > Rating;

        public static Expression<Func<Media, bool>> HasLowerRating(float? Rating) => 
            media => media.UsersRating < Rating;

        public static IQueryable<Media> DoFiltration(this IQueryable<Media> query, FilterQuery fq) 
        {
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
            return query;
        }
    }
}
