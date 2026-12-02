using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data;

namespace SP26ConcertMVCEdwards.Models
{
    public class GenreRepo : IGenreRepo
    {
        private ApplicationDbContext database;

        public GenreRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }
        public List<Genre> GetAllGenres()
        {
            return this.database.Genres.ToList();
        }
    }
}
