using LarpProject.Data;
using LarpProject.Interfaces;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using Microsoft.EntityFrameworkCore;
using LarpProject.Tools;
using static LarpProject.Tools.Enums;

namespace LarpProject.Repositorys
{
  
    public class MediaResourcesRepository: IMediaResourcesRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IResourcesSaveService resourcesSaveService;

        public MediaResourcesRepository(ApplicationDBContext context, IResourcesSaveService res) 
        {
            this.context = context;
            this.resourcesSaveService = res;
        }


   
      

        public async Task AddResourcesToMedia(int mediaId,List<ResourcesCreatingRequest> req) 
        {
            if (req == null) throw new Exception("Request is Empty");
           
            var media = await context.Medias.Include(m => m.Resources).FirstOrDefaultAsync(m => m.Id == mediaId);

            if (media == null) throw new Exception("Theres no such media");

            if (media.CheckForDuplicateMediaResorce(req)) throw new Exception("Request is invalid"); 

            //Will be transactrional in future
            using (var transaction = await context.Database.BeginTransactionAsync())
            {
                try
                {
                    var newResourcesLinks = new List<ResourcesOfMedia>();

                    foreach (var r in req)
                    {
                        var path = await resourcesSaveService.AddResourcesToMedia(mediaId, r);

                        var newResourceLink = new ResourcesOfMedia { MediaId = mediaId, Path = path, Type = r.Type };

                        newResourcesLinks.Add(newResourceLink);
                    }

                    context.ResourcesOfMedias.AddRange(newResourcesLinks);

                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    // Will delete the files that were saved to the file system if the database update fails

                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    // Will delete the files that were saved to the file system if the database update fails

                }
            }

        }

        public async Task ChangePosterOrHorizonPoster(int mediaId, ResourcesCreatingRequest newPosterRequest) 
        { 
            var posterType = newPosterRequest.Type;
            if(posterType != MediaResourceType.Poster && posterType != MediaResourceType.HorizontalBanner) 
            {
                throw new Exception("Invalid request");
            }
            var linkToPoster = await context.ResourcesOfMedias.FirstOrDefaultAsync(r => r.MediaId == mediaId && r.Type == posterType);
            if (linkToPoster != null) 
            {
                context.ResourcesOfMedias.Remove(linkToPoster);
                await resourcesSaveService.DeleteResource(linkToPoster.Path);
            }
            var newPath = await resourcesSaveService.AddResourcesToMedia(mediaId, newPosterRequest);
            var newLinkToPoster = new ResourcesOfMedia { MediaId = mediaId, Path = newPath, Type = posterType};
            context.ResourcesOfMedias.Add(newLinkToPoster);
            await context.SaveChangesAsync();

        }

        public async Task AddNewScreenShots(int mediaId, List<ResourcesCreatingRequest> reqs ) 
        {
            if (reqs == null || reqs.Count() == 0) throw new Exception("U cant add new screenshot with null request");
            if (!await context.Medias.AnyAsync(m => m.Id == mediaId)) throw new Exception("Theres no such media");

            using (var transaction = await context.Database.BeginTransactionAsync())
            {
                try 
                {
                    var newResources = new List<ResourcesOfMedia>();
                    foreach (var req in reqs) 
                    {
                        var path = await resourcesSaveService.AddResourcesToMedia(mediaId, req);
                        var newResLink = new ResourcesOfMedia { MediaId = mediaId, Path = path, Type = MediaResourceType.Screenshot };
                        newResources.Add(newResLink);
                    }
                    context.AddRange(newResources);
                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    // Will delete the files that were saved to the file system if the database update fails

                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    // Will delete the files that were saved to the file system if the database update fails

                }

            }
        }

        //public async Task DeleteScreenShots(int mediaId, List<>)
    }
}
