using System.Security.AccessControl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Models;
using SP26ConcertMVCEdwards.ViewModels;

namespace SP26ConcertMVCEdwards.Controllers
{
    public class EventController : Controller
    {
        private IEventRepo iEventRepo;
        private IArtistRepo iArtistRepo;
        private IVenueRepo iVenueRepo;
        private IGenreRepo iGenreRepo;

        public EventController(IEventRepo eventRepo, IArtistRepo artistRepo, IVenueRepo venueRepo, IGenreRepo genreRepo)
        {
            this.iEventRepo = eventRepo;
            this.iArtistRepo = artistRepo;
            this.iVenueRepo = venueRepo;
            this.iGenreRepo = genreRepo;
        }

        public void CreateDropdowns()
        {
            ViewData["ArtistDropdown"] = new SelectList(this.iArtistRepo.GetAllArtists(), "AristID", "FullName");

            ViewData["VenueDropdown"] = new SelectList(this.iVenueRepo.GetAllVenues(), "VenueID", "VenueName");

            ViewData["GenreDropdown"] = new SelectList(this.iGenreRepo.GetAllGenres(), "GenreID", "Name");
        }

        [HttpGet]
        public IActionResult SearchEvents()
        {
            //create a blank form and send to user 
            CreateDropdowns();
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            return View(viewModel);
        }
        //search botton
        
        public IActionResult SearchEventsResult(SearchEventsViewModel viewModel)
        {
            //collect inputs 
            List<Event> events = this.iEventRepo.GetAllEvents();

            //filter events that match inputs 
            if (viewModel.DateTime != null)
            {
                events = events.Where(e => e.DateTime != null).ToList();
                events = events.Where(e => e.DateTime.Value.Date == viewModel.DateTime).ToList();
            }

            if (!String.IsNullOrEmpty(viewModel.EventName))
            {
                events = events.Where(e => e.EventName.ToLower().Contains(viewModel.EventName.ToLower())).ToList();
            }

            if (viewModel.ArtistID != null)
            {
                events = events.Where(e => e.Artists.Any(a => a.ArtistID == viewModel.ArtistID)).ToList();
            }

            if (viewModel.GenreID != null)
            {
                events = events.Where(e => e.Artists.Any(a => a.Genres.Any(g => g.GenreID == viewModel.GenreID))).ToList();
            }

            if (viewModel.VenueID != null)
            {
                events = events.Where(e => e.Venue.VenueID == viewModel.VenueID).ToList();
            }

            //sort by closest events first 
            events = events.OrderByDescending(e => e.DateTime).ToList();
            //return result
            viewModel.SearchResult = events;

            CreateDropdowns();

            return View("SearchEvents", viewModel);
        }
           

        [HttpGet] //get method, present the user w blank form for data thwey want to add, take that info and process it 
        [Authorize]
        public IActionResult AddEvent(int? venueID)
        {
            //present the user with a form 
            EventViewModel viewModel = new EventViewModel();
            
            if(venueID.HasValue)
            {
                viewModel.VenueID = venueID.Value;
            }


            CreateDropdowns();

            //user fills out the form 

            
            return View(viewModel);
        }

        [HttpPost] //submit the form , post patch delete , eneter post , general validation 
        [Authorize]
        public IActionResult AddEvent(EventViewModel viewModel)
        {
            CreateDropdowns();
            //input vailidation 
            if (!ModelState.IsValid)
            {
                return View();
            }

            //venue cannot have two events at the same time 
            //venue cannot have two events at the same time with te same name (duplicate)
            //viewModel.DateTime.Value = 0; //im missing soemthing here 
            List<Event> events = this.iEventRepo.GetAllEvents();
            if(events.Any(e => 
            e.Venue.VenueID == viewModel.VenueID && 
            e.DateTime != null && 
            e.DateTime.Value.Year == viewModel.DateTime.Value.Year &&
            e.DateTime.Value.Month == viewModel.DateTime.Value.Month &&
            e.DateTime.Value.Day == viewModel.DateTime.Value.Day &&
            e.DateTime.Value.Hour == viewModel.DateTime.Value.Hour))
            {
                //error
                ModelState.AddModelError("Duplicate", "An event at this location and date/time already exists!");
                return View(viewModel);
            }

            //event should not be in the past 
            if (viewModel.DateTime < DateTime.Now)
            {
                ModelState.AddModelError("EventPast", "his location and date/time is in the past!");
                return View(viewModel);
            }

            //add event 
            decimal price = -1.0m;
            if (viewModel.GeneralAdmissionPrice != null)
            {
                price = viewModel.GeneralAdmissionPrice.Value;
            }
            Venue venue = this.iVenueRepo.GetAllVenues().Where(v => v.VenueID == viewModel.VenueID).FirstOrDefault();

            Event @event = new Event(venue, viewModel.EventName, viewModel.DateTime, viewModel.OpenSeatingAvailable, price);

            //save in DB
            int eventID = this.iEventRepo.AddEvent(@event);

            //return success
            return RedirectToAction("SearchEvents");
        }


        [HttpGet]
        [Authorize(Roles = "Employee")]
        public IActionResult EditEvent(int eventID)
        {
            if(eventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }
            //present the user with a form 
            EventViewModel viewModel = new EventViewModel();

            //find the exisitng event 
            Event @event = this.iEventRepo.FindEvent(eventID);

            if(@event == null)
            {
                return RedirectToAction("SearchEvents");
            }
            
            viewModel.EventName = @event.EventName;
            viewModel.DateTime = @event.DateTime;
            viewModel.GeneralAdmissionPrice = @event.GeneralAdmissionPrice;
            viewModel.OpenSeatingAvailable = @event.OpenSeatingAvailable;
            viewModel.VenueID = @event.Venue.VenueID;

            CreateDropdowns();

            //user fills out the form 


            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public IActionResult EditEvent(EventViewModel viewModel)
        {
            //input validation 
            if(!ModelState.IsValid)
            {
                return View(viewModel);
            }

            //venue cannot have two events at the same time 
            //venue cannot have two events at the same time with te same name (duplicate)
            //viewModel.DateTime.Value = 0; //im missing soemthing here 
            List<Event> events = this.iEventRepo.GetAllEvents();
            if (events.Any(e => e.Venue.VenueID == viewModel.VenueID &&
            e.DateTime != null &&
            e.DateTime.Value.Year == viewModel.DateTime.Value.Year &&
            e.DateTime.Value.Month == viewModel.DateTime.Value.Month &&
            e.DateTime.Value.Day == viewModel.DateTime.Value.Day &&
            e.DateTime.Value.Hour == viewModel.DateTime.Value.Hour))
            {
                //error
                ModelState.AddModelError("Duplicate", 
                    "An event at this location and date/time already exists!");
                return View(viewModel);
            }

            //event should not be in the past 
            if (viewModel.DateTime <= DateTime.Now)
            {
                ModelState.AddModelError("EventPast", "This event has already taken place!");
                return View(viewModel);
            }

            //Edit event 
            decimal price = -1.0m;
            if (viewModel.GeneralAdmissionPrice != null)
            {
                price = viewModel.GeneralAdmissionPrice.Value;
            }

            Venue venue = this.iVenueRepo.GetAllVenues().Where(v => v.VenueID == viewModel.VenueID).FirstOrDefault();

            //find the exisitng event 
            Event @event = this.iEventRepo.FindEvent(viewModel.EventID);

            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            //event should not be in the past 
            if (@event.DateTime <= DateTime.Now)
            {
                ModelState.AddModelError("EventPast", "This event has already taken place!");
                return View(viewModel);
            }

            @event.EventName = viewModel.EventName;
            @event.DateTime = viewModel.DateTime;
            @event.GeneralAdmissionPrice = price;
            @event.OpenSeatingAvailable = viewModel.OpenSeatingAvailable;
            @event.Venue = venue;

            //save in DB
            this.iEventRepo.EditEvent(@event);

            //return success
            return RedirectToAction("SearchEvents");

            //return View(viewModel);
        
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ConfirmDeleteEvent(int eventID)
        {
            if (eventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }
            //present the user with a form 
            EventViewModel viewModel = new EventViewModel();

            //find the exisitng event 
            Event @event = this.iEventRepo.FindEvent(eventID);

            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            viewModel.EventName = @event.EventName;
            viewModel.DateTime = @event.DateTime;
            viewModel.GeneralAdmissionPrice = @event.GeneralAdmissionPrice;
            viewModel.OpenSeatingAvailable = @event.OpenSeatingAvailable;
            viewModel.VenueID = @event.Venue.VenueID;

            CreateDropdowns();

            //user fills out the form 
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEvent(EventViewModel viewModel)
        {
            //input validation
            if (viewModel.EventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }

            //find the exisitng event 
            Event @event = this.iEventRepo.FindEvent(viewModel.EventID);

            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }

            //event should not be in the past 
            if (@event.DateTime <= DateTime.Now)
            {
                ModelState.AddModelError("EventPast", "This event has already taken place!");
                return View("ConfirmDeleteEvent", viewModel);
            }

            // if any tickets sold 
            if(@event.Tickets.Any())
            {
                ModelState.AddModelError("TicketsSold", "This event already has tickets sold!");
                return View("ConfirmDeleteEvent", viewModel);
            }

            //delete record 
            this.iEventRepo.DeleteEvent(@event);

            //return user somewhere 
            return RedirectToAction("SearchEvents");
        }

        
        public IActionResult ViewEventDetails(int eventID)
        {
            //retrieve event from DB
            if(eventID < 1)
            {
                return RedirectToAction("SearchEvents");
            }

            Event @event = this.iEventRepo.FindEvent(eventID);

            if (@event == null)
            {
                return RedirectToAction("SearchEvents");
            }
            //send to the view 
            return View(@event);
        }

        
    }//class 
}//namespace 
