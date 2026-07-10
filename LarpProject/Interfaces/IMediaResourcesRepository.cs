using LarpProject.Requests.CreationRequests;

namespace LarpProject.Interfaces
{
    public interface IMediaResourcesRepository
    {
        Task AddResourcesToMedia(int mediaId, List<ResourcesCreatingRequest> req);
    }
}
