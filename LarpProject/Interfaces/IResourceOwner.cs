using LarpProject.Models;
using System.Diagnostics;

namespace LarpProject.Interfaces
{
    public interface IResourceOwner<out TResource> where TResource : IResource
    {
        int Id { get; set; }
        IEnumerable<TResource> Resources { get; }
    }
}
