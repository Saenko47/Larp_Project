using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using static LarpProject.Tools.Enums;

namespace LarpProject.Tools
{
    public static class MediaResourceDuplicateCheck
    {
        public static bool CheckForDuplicateMediaResorce(this Media media, List<ResourcesCreatingRequest> reqs) 
        {
            bool hasMultiplePosters = reqs.Where(r => r.Type == MediaResourceType.Poster).Skip(1).Any();


            bool hasMultipleHorizontalBanners = reqs.Where(r => r.Type == MediaResourceType.HorizontalBanner).Skip(1).Any();

            if (hasMultipleHorizontalBanners || hasMultipleHorizontalBanners) return true;

            bool hasIncomingPoster = reqs.Any(r => r.Type == MediaResourceType.Poster);
            bool hasIncomingBanner = reqs.Any(r => r.Type == MediaResourceType.HorizontalBanner);

            bool dbHasPoster = media.Resources.Any(mr => mr.Type == MediaResourceType.Poster);
            bool dbHasBanner = media.Resources.Any(mr => mr.Type == MediaResourceType.HorizontalBanner);

            if (dbHasPoster && hasIncomingPoster) return true;
            if (dbHasBanner && hasIncomingBanner) return true;

            return false;
        }

        public static bool CheckForDuplicatePersonResource(this Person person, List<ResourcesCreatingRequest> reqs) 
        {
            bool hasMultipleAvatars = reqs.Where(r => r.Type == MediaResourceType.Poster).Skip(1).Any();
           

            bool hasMultipleHorizontalBanners = reqs.Where(r => r.Type == MediaResourceType.HorizontalBanner).Skip(1).Any();

            if (hasMultipleAvatars || hasMultipleHorizontalBanners) return true;

            bool hasIncomingAvatar = reqs.Any(r => r.Type == MediaResourceType.Poster);
            bool hasIncomingBanner = reqs.Any(r => r.Type == MediaResourceType.HorizontalBanner);

            bool dbHasPoster = person.Resources.Any(mr => mr.Type == MediaResourceType.Poster);
            bool dbHasBanner = person.Resources.Any(mr => mr.Type == MediaResourceType.HorizontalBanner);

            if (dbHasPoster && hasIncomingAvatar) return true;
            if (dbHasBanner && hasIncomingBanner) return true;

            return false;
        }
    }
}
