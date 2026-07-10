using LarpProject.Models;

namespace LarpProject.Interfaces
{
    public interface IMediaRepository
    {
        Task ChangeUsersRatingOfMedia(Media media, float newRating);
    }   
}
