namespace LarpProject.Tools
{
    public static class Enums
    {
        public enum MediaType
        {
            Book = 1,
            Movie = 2,
            TVShow = 3,
            VideoGame = 4,
            Music = 5,
            Anime = 6
        }

        public enum GenreType
        {
            Action = 1,
            Adventure = 2,
            Comedy = 3,
            Drama = 4,
            Fantasy = 5,
            Horror = 6,
            Mystery = 7,
            Romance = 8,
            ScienceFiction = 9,
            Thriller = 10
        }

        public enum RatingSource
        {
            IMDb = 1,
            Metacritic = 2,
            MyAnimeList = 3,
            KinoPoisk = 4
        }

       
        public enum MediaResourceType
        {
            Poster = 1,
            HorizontalBanner = 2,
            Screenshot = 3
        }
        public enum ResourceSourceType 
        { 
        Person = 1,
        Media
        }

        public enum ResourceFormat
        {
            jpg,
            jpeg,
            png,
            gif,
            webp,
            bmp,
            tiff,
            svg,
            avif,
            heic,
            ico
        }
    }
}
