using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Models;
using SP26ConcertMVCEdwards.ViewModels;

namespace SP26ConcertMVCEdwards.Controllers
{
    [Authorize]
    public class TicketController : Controller
    {
        private IEventRepo iEventRepo;
        private ITicketRepo iTicketRepo;
        private IAppUserRepo iAppUserRepo;
        private IVenueRepo iVenueRepo;

        public TicketController(IEventRepo eventRepo, ITicketRepo ticketRepo, IAppUserRepo appUserRepo, IVenueRepo venueRepo)
        {
            this.iEventRepo = eventRepo;
            this.iTicketRepo = ticketRepo;
            this.iAppUserRepo = appUserRepo;
            this.iVenueRepo = venueRepo;
        }

        public IActionResult? PurchaseTicketChecks(Event @event)
        {
            if (@event == null)
            {
                return NotFound();
            }

            //event is past 
            if (@event.DateTime < DateTime.Now)
            {
                ModelState.AddModelError("EventPast", "This event has already occurred.");
                return RedirectToAction("SearchEvents", "Event");
            }

            //calc if event is sold out 
            //tickets sold < capacity
            int soldTicketCount = this.iTicketRepo.GetAllTickets()
                .Count(ticket => ticket.Event?.EventID == @event.EventID);
            if (soldTicketCount >= @event.Venue.Capacity)
            {
                ModelState.AddModelError("SoldOut", "This event is sold out.");
                return RedirectToAction("SearchEvents", "Event");
            }
            return null;
        }




        [HttpGet] //click buy button
        public IActionResult ConfirmPurchaseTicket(int eventID)
        {
            Event @event = this.iEventRepo.FindEvent(eventID);

            IActionResult result = PurchaseTicketChecks(@event);
            if (result != null)
            {
                return result;
            }

            return View(BuildPurchaseTicketViewModel(@event));
        }

        // time delay
        [HttpPost] //click confirm button
        public IActionResult PurchaseTicket(PurchaseTicketViewModel viewModel)
        {
            Event @event = this.iEventRepo.FindEvent(viewModel.EventID);
            IActionResult result = PurchaseTicketChecks(@event);
            if (result != null)
            {
                return result;
            }

            Venue venue = this.iVenueRepo.FindVenue(@event.Venue.VenueID);
            List<int> selectedSeatIDs = viewModel.SelectedSeatIDs.Distinct().ToList();
            Dictionary<int, Ticket> unavailableSeats = this.iTicketRepo.GetAllTickets()
                .Where(t => t.Event?.EventID == @event.EventID && t.Seat != null)
                .ToDictionary(t => t.Seat.SeatID);
            HashSet<int> venueSeatIDs = venue.Sections
                .SelectMany(section => section.Rows)
                .SelectMany(row => row.Seats)
                .Select(seat => seat.SeatID)
                .ToHashSet();

            if (selectedSeatIDs.Count == 0)
            {
                ModelState.AddModelError(nameof(viewModel.SelectedSeatIDs), "Select at least one available seat.");
            }
            if (selectedSeatIDs.Any(seatID => !venueSeatIDs.Contains(seatID)))
            {
                ModelState.AddModelError(nameof(viewModel.SelectedSeatIDs), "One or more selected seats are not part of this venue.");
            }
            if (selectedSeatIDs.Any(seatID => unavailableSeats.ContainsKey(seatID)))
            {
                ModelState.AddModelError(nameof(viewModel.SelectedSeatIDs), "One or more selected seats are no longer available.");
            }

            if (!ModelState.IsValid)
            {
                //rebuild the whole page (event name, date, seat map) and keep the user's seat picks
                PurchaseTicketViewModel redisplay = BuildPurchaseTicketViewModel(@event);
                redisplay.SelectedSeatIDs = selectedSeatIDs.Where(id => !unavailableSeats.ContainsKey(id)).ToList();
                return View("ConfirmPurchaseTicket", redisplay);
            }

            AppUser user = this.iAppUserRepo.GetCurrentAppUser();
            foreach (int seatID in selectedSeatIDs)
            {
                Seat seat = venue.Sections
                    .SelectMany(section => section.Rows)
                    .SelectMany(row => row.Seats)
                    .Single(seat => seat.SeatID == seatID);
                this.iTicketRepo.AddTicket(new Ticket(user, @event, true, @event.GeneralAdmissionPrice, seat));
            }

            return RedirectToAction("MyTickets");
        }

        private PurchaseTicketViewModel BuildPurchaseTicketViewModel(Event @event)
        {
            Venue venue = this.iVenueRepo.FindVenue(@event.Venue.VenueID);
            Dictionary<int, Ticket> eventTickets = this.iTicketRepo.GetAllTickets()
                .Where(t => t.Event?.EventID == @event.EventID && t.Seat != null)
                .ToDictionary(t => t.Seat.SeatID);

            return new PurchaseTicketViewModel
            {
                EventID = @event.EventID,
                EventName = @event.EventName,
                EventDateTime = @event.DateTime ?? DateTime.MinValue,
                Price = @event.GeneralAdmissionPrice,
                VenueName = venue.VenueName,
                Sections = BuildSections(venue, eventTickets)
            };
        }

        private List<SectionViewModel> BuildSections(Venue venue, Dictionary<int, Ticket> eventTickets)
        {
            //the database returns sections/rows/seats in no set order, so sort them
            //(by length first so "Row 10" comes after "Row 9", not after "Row 1")
            return venue.Sections.OrderBy(s => s.SectionName.Length).ThenBy(s => s.SectionName).Select(section => new SectionViewModel
            {
                SectionID = section.SectionID,
                SectionName = section.SectionName,
                Rows = section.Rows.OrderBy(r => r.Name.Length).ThenBy(r => r.Name).Select(row => new RowViewModel
                {
                    RowID = row.RowID,
                    RowName = row.Name,
                    Seats = row.Seats.OrderBy(s => s.Name.Length).ThenBy(s => s.Name).Select(seat => new SeatViewModel
                    {
                        SeatID = seat.SeatID,
                        SeatName = seat.Name,
                        Status = eventTickets.TryGetValue(seat.SeatID, out Ticket ticket)
                            ? (ticket.Paid ? SeatStatus.Sold : SeatStatus.Held)
                            : SeatStatus.Available
                    }).ToList()
                }).ToList()
            }).ToList();
        }

        public IActionResult MyTickets()
        {
            AppUser user = this.iAppUserRepo.GetCurrentAppUser();

            if (user == null)
            {
                return Challenge();
            }

            List<Ticket> tickets = this.iTicketRepo.GetAllTickets()
                .Where(t => t.AppUser != null && t.AppUser.Id == user.Id)
                .ToList();

            return View(tickets);
        }
    }
}
