using LarpProject.Requests.CreationRequests;
using static LarpProject.Tools.Enums;

namespace LarpProject.Interfaces
{
    public interface IMediaRatingRepository
    {
        Task AddRatingsToMedia(int mediaId, List<RatingCreatingRequest> ratings, bool SaveMode);
        Task RemoveRatingFromMedia(int mediaId, RatingSource sourceToDelete);
    }
}
