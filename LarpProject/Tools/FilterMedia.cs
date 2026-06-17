using LarpProject.Models;
using System.Linq.Expressions;
using static LarpProject.Tools.Enums;

namespace LarpProject.Tools
{
    public static class FilterMedia
    {
        public static Expression<Func<Media, bool>> HasGenres(List<GenreType> genresEnum)
            => media => genresEnum.All(targetEnum => media.Genres.Any(mg => mg.Genre.Type == targetEnum));

        public static Expression<Func<Media, bool>> HasTags(List<string> tags) =>
            media => tags.All(targetTag => media.Tags.Any(mt => mt.Tag.TagName == targetTag));

        public static Expression<Func<Media, bool>> HasHigherRating(float? Rating) =>
            media => media.UsersRating > Rating;

        public static Expression<Func<Media, bool>> HasLowerRating(float? Rating) => 
            media => media.UsersRating < Rating;

    }
}
