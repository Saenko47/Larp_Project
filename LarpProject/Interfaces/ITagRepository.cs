namespace LarpProject.Interfaces
{
    public interface ITagRepository
    {
         Task CreateTag(string tagName);
        Task CreateTags(List<string> tagNames);
    }
}
