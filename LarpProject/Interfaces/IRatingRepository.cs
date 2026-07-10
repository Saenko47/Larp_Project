using LarpProject.Requests.CreationRequests;

namespace LarpProject.Interfaces
{
    public interface IRatingRepository
    {
        Task<List<int>> CreateRatings(List<RatingCreatingRequest> req);
    }
}
