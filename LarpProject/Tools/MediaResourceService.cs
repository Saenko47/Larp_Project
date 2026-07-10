using LarpProject.Interfaces;
using LarpProject.Models;
using LarpProject.Requests.CreationRequests;
using System.Runtime.CompilerServices;

namespace LarpProject.Tools
{
    public class MediaResourceService: IResourcesSaveService
    {
     

        private const string rootDirectory = "MideaResources";
        private const string screenshotRootDirectory = "Screenshots";
        private const string defaultResoursecRoot = "DefMeidiaRes";

        private string CheckOrCreateRootDirectory(int mediaId) 
        {
            string mediaRootPath = Path.Combine(rootDirectory, mediaId.ToString());

            string screenshotsPath = Path.Combine(mediaRootPath, screenshotRootDirectory);

            if (!Directory.Exists(screenshotsPath))
            {
                Directory.CreateDirectory(screenshotsPath);
            }

            return mediaRootPath;
        }

        private async Task<string> SaveResource(string path, ResourcesCreatingRequest res) 
        {
            if (res == null)  throw new Exception($"Request is Empty");

            if (res.File == null) return null;

            string fullPath;

            if (res.Type == Enums.MediaResourceType.Screenshot)
            {
                string screenshotFolder = Path.Combine(path, screenshotRootDirectory);

               
                int currentScreenshotNumber = Directory.EnumerateFiles(screenshotFolder).Count();

                fullPath = Path.Combine(screenshotFolder, $"{currentScreenshotNumber}.{res.Format}");
            }
            else
            {
                fullPath = Path.Combine(path, $"{res.Type}.{res.Format}");
            }

            using (var stream = new FileStream(fullPath, FileMode.Create)) 
            { 
            await res.File.CopyToAsync(stream);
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

                return Path.Combine(defaultResoursecRoot, $"default_{res.Type}.jpg");
            }
         
            string path = CheckOrCreateRootDirectory(mediaId);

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
