using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Models
{
    public interface IGenreRepo
    {
        public List<Genre> GetAllGenres();
    }
}
