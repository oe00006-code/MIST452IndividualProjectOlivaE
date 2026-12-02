using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp;
using Newtonsoft.Json;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Models;

namespace SP26ConcertMVCEdwards.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private IVenueRepo iVenueRepo;

        public HomeController(ILogger<HomeController> logger, IVenueRepo venueRepo)
        {
            _logger = logger;
            iVenueRepo = venueRepo;
        }

        public IActionResult Index()
        {
            List<MapMarker> mapMarkers = new List<MapMarker>();
            List<Venue> venues = this.iVenueRepo.GetAllVenues();

            foreach (Venue venue in venues)
            {
                if (venue.Latitude.HasValue && venue.Longitude.HasValue)
                {
                    MapMarker mapMarker = new MapMarker(venue.Latitude.Value, venue.Longitude.Value, venue.VenueName, venue.VenueID);
                    mapMarkers.Add(mapMarker);

                }
            }

            ViewData["MapMarkers"] = JsonConvert.SerializeObject(mapMarkers);

            return View();
        }

        

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
