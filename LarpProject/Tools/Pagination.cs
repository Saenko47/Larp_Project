using System.Collections;

namespace LarpProject.Tools
{
    public static class Pagination
    {
        public static IQueryable<T> DoPagination<T>(this IQueryable<T> collection,PageQuerry pq) 
        {
            var page = pq.Page < 1 ? 1 : pq.Page;

            return collection.Skip((page-1)*pq.AmountOfCards).Take(pq.AmountOfCards);
        }
    }
}
