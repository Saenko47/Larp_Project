using LarpProject.Requests.CreationRequests;

namespace LarpProject.Interfaces
{
    public interface IResourcesSaveService
    {
       
        Task<string> AddResourcesToMedia(int mediaId, ResourcesCreatingRequest res);
        Task DeleteResource(string path);
    }
}
