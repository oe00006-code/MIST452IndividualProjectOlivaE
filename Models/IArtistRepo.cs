using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Models
{
    public interface IArtistRepo
    {
        public List<Artist> GetAllArtists();
    }
}
