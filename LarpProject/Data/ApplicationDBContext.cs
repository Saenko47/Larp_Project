using LarpProject.Models;
using Microsoft.EntityFrameworkCore;

namespace LarpProject.Data
{
    public class ApplicationDBContext:DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public  DbSet<Media> Medias { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<MediaTag> MediaTags { get; set; }
        public DbSet<MediaGenre> MediaGenres { get; set; }
        public DbSet<MediaRating> MediaRatings { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<ResourcesOfMedia> ResourcesOfMedias { get; set; }
        public DbSet<ResourcesOfPerson> ResourcesOfPeoples { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Media>()
        .HasIndex(m => m.Name)
        .IsUnique();

            modelBuilder.Entity<MediaTag>(entity =>
            {
                entity.HasOne(e => e.Media)
                .WithMany(m => m.Tags)
                .HasForeignKey(e => e.MediaId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Tag)
                .WithMany(t => t.Tags)
                .HasForeignKey(e => e.TagId)
                .OnDelete(DeleteBehavior.Cascade);
            }

            );

            modelBuilder.Entity<MediaGenre>(entity =>
            {
                entity.HasOne(e => e.Media)
                .WithMany(m => m.Genres)
                .HasForeignKey(e => e.MediaId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Genre)
                .WithMany(g => g.Genres)
                .HasForeignKey(e => e.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MediaRating>(entity =>
            {
                entity.HasOne(e => e.Media)
                 .WithMany(m => m.Ratings)
                 .HasForeignKey(e => e.MediaId)
                 .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Rating)
                .WithMany(r => r.Ratings)
                .HasForeignKey(e => e.RatingId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Review>(entity =>
            {
                
                entity.HasIndex(r => new { r.MediaId, r.PersonId }).IsUnique();

                entity.HasOne(r => r.Media)
                    .WithMany(m => m.Reviews)
                    .HasForeignKey(r => r.MediaId)
                    .OnDelete(DeleteBehavior.Cascade); 

                entity.HasOne(r => r.Person)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(r => r.PersonId)
                    .OnDelete(DeleteBehavior.Restrict); 
            });


            modelBuilder.Entity<Comment>(entity => 
            {
                entity.HasOne(e => e.Media)
                 .WithMany(m => m.Comments)
                 .HasForeignKey(e => e.MediaId)
                 .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Person)
                .WithMany(p => p.Comments)
                .HasForeignKey(e => e.PersonId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ResourcesOfMedia>()
                .HasOne(r => r.Media)
                .WithMany(m => m.Resources)
                .HasForeignKey(r => r.MediaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResourcesOfPerson>()
                .HasOne(r => r.Person)
                .WithMany(p => p.Resources)
                .HasForeignKey(r => r.PersonId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
