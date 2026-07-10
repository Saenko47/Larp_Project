namespace LarpProject.Interfaces
{
    public interface IMediaTagRepository
    {
        Task AddToTagsToMedia(int mediaId, List<string> tags, bool SaveMode);
        Task RemoveTagsFromMedia(int mediaId, List<string> tagToDelete);
    }
}
