using LarpProject.Data;
using LarpProject.Interfaces;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using LarpProject.Requests.RedactRequest;
using Microsoft.EntityFrameworkCore;


namespace LarpProject.Repositorys
{
    public class ReviewRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMediaRepository mediaRepository;

        public ReviewRepository(ApplicationDBContext context, IMediaRepository rep) 
        {
            this.context = context;
            this.mediaRepository = rep;
        }

        public async Task CreateReview(ReviewCreateRequest req) 
        {
            if (req == null) throw new Exception("Request is empty");

            var person = await context.Persons.FirstOrDefaultAsync(p => p.Id == req.PersonId);
            if (person == null) throw new Exception("Theres no such person");

            var media = await context.Medias.Include(m => m.Reviews).FirstOrDefaultAsync(m => m.Id == req.MediaId);
            if(media == null) throw new Exception("Theres no such media");

            var isExist = media.Reviews.Any(r => r.PersonId == person.Id);
            if (isExist) throw new Exception("Theres can be only one review on one media");

            var newReview = new Review { MediaId = media.Id, PersonId = person.Id, Rating = req.Rating, TextOfReview = req.TextOfReview };
          
            context.Reviews.Add(newReview);

            await mediaRepository.ChangeUsersRatingOfMedia(media, req.Rating);

            await context.SaveChangesAsync();

        }


        public async Task RedactReview(RedactReviewRequest req) 
        {
            if (req == null || req.TextOfReview == null) throw new Exception("Request is empty");

            var review = await context.Reviews.FirstOrDefaultAsync(r => r.Id == req.Id);

            if (review == null) throw new Exception("Theres no such reviev");

            if (req.TextOfReview != null) 
            {
                review.TextOfReview = req.TextOfReview;
            }

            if (req.Rating != -1) 
            {
                review.Rating = req.Rating;
            }

            await context.SaveChangesAsync();
           
            
        }
    }
}
