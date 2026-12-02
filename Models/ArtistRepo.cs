using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data;

namespace SP26ConcertMVCEdwards.Models
{
    public class ArtistRepo : IArtistRepo
    {
        private ApplicationDbContext database;

        public ArtistRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }
        public List<Artist> GetAllArtists()
        {
            return this.database.Artists.ToList();
        }
    }
}
