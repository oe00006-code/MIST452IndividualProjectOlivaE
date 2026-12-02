using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data;

namespace SP26ConcertMVCEdwards.Models
{
    public class VenueRepo : IVenueRepo
    {
        private ApplicationDbContext database;
        //dependancy injection 
        public VenueRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public Venue FindVenue(int venueID)
        {
            return this.database.Venues
                .Include(v => v.Sections)
                .ThenInclude(s => s.Rows)
                .ThenInclude(r => r.Seats)
                .FirstOrDefault(v => v.VenueID == venueID);
        }

        public List<Venue> GetAllVenues()
        {
            //Connect to DB
            return database.Venues.Include(v => v.Events).ToList();
            //Get all venues 

            //return 
        }
    }
}
