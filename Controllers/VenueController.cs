using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Models;

namespace SP26ConcertMVCEdwards.Controllers
{

    public class VenueController : Controller
    {
        private IVenueRepo iVenueRepo;
        private ITicketRepo iTicketRepo;
        //dependancy injection
        //dependancy inversion
        public VenueController(IVenueRepo venueRepo, ITicketRepo ticketRepo)
        {
            this.iVenueRepo = venueRepo;
            this.iTicketRepo = ticketRepo;
        }
        public IActionResult ListAllVenues()
        {
            //create list of venues - not directly connect to DB
            List<Venue> venues = this.iVenueRepo.GetAllVenues();
            //send the venue list to the user
            return View(venues);
        }

        [Authorize(Roles = "Employee")]
        public IActionResult RevenueByVenue()
        {
            List<Venue> venues = this.iVenueRepo.GetAllVenues();
            List<Ticket> tickets = this.iTicketRepo.GetAllTickets();

            //one bar per venue: total cost of every ticket sold for that venue's events
            List<DataPoint> dataPoints = new List<DataPoint>();
            foreach (Venue venue in venues)
            {
                decimal revenue = tickets
                    .Where(t => t.Event != null && t.Event.Venue != null && t.Event.Venue.VenueID == venue.VenueID)
                    .Sum(t => t.Cost);

                dataPoints.Add(new DataPoint(venue.VenueName ?? "Unnamed Venue", revenue, venue.VenueID));
            }

            //biggest earner first
            dataPoints = dataPoints.OrderByDescending(d => d.Y).ToList();

            ViewData["DataPoints"] = JsonConvert.SerializeObject(dataPoints);
            ViewData["TotalRevenue"] = dataPoints.Sum(d => d.Y);

            return View();
        }
    }
}
