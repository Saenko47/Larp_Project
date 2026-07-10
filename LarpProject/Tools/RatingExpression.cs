using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;

namespace LarpProject.Tools
{
    public static class RatingExpression
    {
        public static List<RatingCreatingRequest> CheckForDuplicates(this Media media, List<RatingCreatingRequest> req) 
        {
            return req.Where(r => media.Ratings.All(m => m.Rating.RatingSource != r.RatingSource)).ToList();
        }
    }
}
