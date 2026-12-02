using Microsoft.AspNetCore.Mvc;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Models;

namespace SP26ConcertMVCEdwards.Controllers
{

    public class VenueController : Controller
    {
        private IVenueRepo iVenueRepo;
        //dependancy injection
        //dependancy inversion
        public VenueController(IVenueRepo venueRepo)
        {
            this.iVenueRepo = venueRepo;
        }
        public IActionResult ListAllVenues()
        {
            //create list of venues - not directly connect to DB
            List<Venue> venues = this.iVenueRepo.GetAllVenues();
            //get venues from database
            //get venues from the database
            //add venues to the list 
            //send the venue list to the user 
            return View(venues);
        }
    }
}
