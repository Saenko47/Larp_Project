using LarpProject.Interfaces;
using LarpProject.Requests.CreationRequests;
using static LarpProject.Tools.Enums;

namespace LarpProject.Tools
{
    public class SaveMediaToStorage: IResourcesSaveService
    {


        private readonly Dictionary<ResourceSourceType, string> PATH_TO_MEDIA_DIRECTORY = new Dictionary<ResourceSourceType, string>()
        {
            {ResourceSourceType.Media,"MideaResources"  },
             {ResourceSourceType.Person,"PersonResources"  },

        };

        private readonly Dictionary<ResourceSourceType, string> PATH_TO_DEFAULT_MEDIA_DIRECTORY = new Dictionary<ResourceSourceType, string>()
        {
            {ResourceSourceType.Media,"DefMeidiaRes"  },
             {ResourceSourceType.Person,"DefPersonRes"  },

        };


        private const string screenshotRootDirectory = "Screenshots";

        private string CheckOrCreateRootDirectory(int mediaId, ResourceSourceType res)
        {
            string mediaRootPath = Path.Combine(PATH_TO_MEDIA_DIRECTORY[res], mediaId.ToString());

            string screenshotsPath = Path.Combine(mediaRootPath, screenshotRootDirectory);

            if (!Directory.Exists(screenshotsPath))
            {
                Directory.CreateDirectory(screenshotsPath);
            }

            return mediaRootPath;
        }
        public async Task<string> SaveResource(string path,ResourcesCreatingRequest req) 
        {
            if (req == null) throw new Exception("Request is empty");

          
            string fullPath;
            if (req.Type == Enums.MediaResourceType.Screenshot)
            {
                string screenshotFolder = Path.Combine(path, screenshotRootDirectory);


                int currentScreenshotNumber = Directory.EnumerateFiles(screenshotFolder).Count();

                fullPath = Path.Combine(screenshotFolder, $"{currentScreenshotNumber}.{req.Format}");
            }
            else
            {
                fullPath = Path.Combine(path, $"{req.Type}.{req.Format}");
            }

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await req.File.CopyToAsync(stream);
            }
            return fullPath;


        }
        public async Task<string> AddResourcesToMedia(int mediaId, ResourcesCreatingRequest res)
        {
            if (res == null) throw new Exception($"Request is Empty");


            if (res.File == null)
            {
                if (res.Type == Enums.MediaResourceType.Screenshot)
                {
                    throw new Exception("Screenshot cannot be null!");
                }

                return Path.Combine(PATH_TO_DEFAULT_MEDIA_DIRECTORY[res.ResourceSourceType], $"default_{res.Type}.jpg");
            }

            string path = CheckOrCreateRootDirectory(mediaId, res.ResourceSourceType);

            return await SaveResource(path, res);

        }

        public async Task DeleteResource(string path)
        {
            if (string.IsNullOrEmpty(path)) throw new Exception("Path is empty");

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

    }
}
