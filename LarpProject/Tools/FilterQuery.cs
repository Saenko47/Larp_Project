using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using static LarpProject.Tools.Enums;

namespace LarpProject.Tools
{
    public class FilterQuery
    {
        public List<GenreType>? Genres { get; set; } = null;
        public List<string>? Tags { get; set; } = null;
        public float? MaxRating { get; set; } = null;
        public float? MinRating { get; set; } = null;

    }
}
