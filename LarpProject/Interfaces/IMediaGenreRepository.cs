namespace LarpProject.Interfaces
{
    public interface IMediaGenreRepository
    {
        Task AddToGenreToMedia(int mediaId, List<string> genres, bool SaveMode);
        Task RemoveGenreFromMedia(int mediaId, List<string> genreToDelete);
    }
}
