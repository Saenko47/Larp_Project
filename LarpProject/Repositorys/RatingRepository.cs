using LarpProject.Data;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;

namespace LarpProject.Repositorys
{
    public class RatingRepository
    {
        private readonly ApplicationDBContext context;

        public RatingRepository(ApplicationDBContext context)
        {
            this.context = context;
        }

        public async Task<List<int>> CreateRatings(List<RatingCreatingRequest> req) //we will assume that req already filtrated
        {
            if (req == null) 
            {
                throw new Exception("req is empty");
            }
            var newRatings = req.Select(r => new Rating { RatingSource = r.RatingSource, RatingOfMedia = r.RatingOfMedia }).ToList();

            context.Ratings.AddRange(newRatings);
            await context.SaveChangesAsync();

            var newRatingIds = newRatings.Select(nr => nr.Id).ToList();

            return newRatingIds;
        } 
    }
}
