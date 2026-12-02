using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Models
{
    public interface IVenueRepo
    {
        public List<Venue> GetAllVenues();
        public Venue FindVenue(int VenueID);
    }
}
