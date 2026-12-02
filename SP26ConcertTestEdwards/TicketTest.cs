using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Controllers;
using SP26ConcertMVCEdwards.Models;
using SP26ConcertMVCEdwards.ViewModels;

namespace SP26ConcertTestEdwards
{
    public class TicketTest
    {
        private Mock<IEventRepo> mockEventRepo { get; set; }
        private Mock<ITicketRepo> mockTicketRepo { get; set; }
        private Mock<IAppUserRepo> mockAppUserRepo { get; set; }
        private Mock<IVenueRepo> mockVenueRepo { get; set; }
        private TicketController controller { get; set; }

        public TicketTest()
        {
            this.mockEventRepo = new Mock<IEventRepo>();
            this.mockTicketRepo = new Mock<ITicketRepo>();
            this.mockAppUserRepo = new Mock<IAppUserRepo>();
            this.mockVenueRepo = new Mock<IVenueRepo>();

            //default: no tickets sold yet (a test can override this)
            this.mockTicketRepo.Setup(m => m.GetAllTickets()).Returns(new List<Ticket>());

            this.controller = new TicketController(this.mockEventRepo.Object, this.mockTicketRepo.Object, this.mockAppUserRepo.Object, this.mockVenueRepo.Object);
        }

        //a venue with one section, one row and one seat (SeatID 10), for the seating chart
        private Venue CreateVenueWithSeat(int capacity)
        {
            Venue venue = new Venue() { VenueID = 1, VenueName = "Test Venue", Capacity = capacity };
            Section section = new Section("Section 1") { SectionID = 1, Venue = venue };
            Row row = new Row(section, "1") { RowID = 1 };
            Seat seat = new Seat(row, "1") { SeatID = 10 };
            row.Seats.Add(seat);
            section.Rows.Add(row);
            venue.Sections.Add(section);
            return venue;
        }

        [Fact]
        public void ShouldPurchaseTicket()
        {
            //arrange 
            PurchaseTicketViewModel viewModel = new PurchaseTicketViewModel()
            {
                EventID = 1,
                EventName = "Concert",
                EventDateTime = DateTime.Now.AddDays(1),
                Price = 50.00m,
                SelectedSeatIDs = new List<int> { 10 }   //the user picked seat 10
            };
            Ticket newTicket = null;
            this.mockTicketRepo.Setup(m => m.AddTicket(It.IsAny<Ticket>())).Callback<Ticket>
            (t => newTicket = t);

            Venue venue = CreateVenueWithSeat(100);
            Event @event = new Event()
            {
                EventID = viewModel.EventID,
                EventName = viewModel.EventName,
                DateTime = viewModel.EventDateTime,
                GeneralAdmissionPrice = viewModel.Price,
                OpenSeatingAvailable = true,
                Venue = venue

            };
            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(@event);
            this.mockVenueRepo.Setup(m => m.FindVenue(venue.VenueID)).Returns(venue);

            AppUser user = new AppUser("test@test.com", "test123", "Test", "User");
            user.Id = "1";
            this.mockAppUserRepo.Setup(m => m.GetCurrentAppUser()).Returns(user);
            //act
            this.controller.PurchaseTicket(viewModel);
            //assert
            this.mockTicketRepo.Verify(m => m.AddTicket(It.IsAny<Ticket>()), Times.Once);
            Assert.Equal(viewModel.EventID, newTicket.Event.EventID);
            Assert.Equal(viewModel.Price, newTicket.Cost);
            Assert.True(newTicket.Paid);
            Assert.Equal(user.Id, newTicket.AppUser.Id);
            Assert.Equal(user.Email, newTicket.AppUser.Email);
            Assert.Equal(10, newTicket.Seat.SeatID);

        }

        [Fact]
        public void ShouldNotPurchaseTicketEventPast()
        {
            //arrange 
            PurchaseTicketViewModel viewModel = new PurchaseTicketViewModel()
            {
                EventID = 1,
                EventName = "Concert",
                EventDateTime = new DateTime(2026, 01, 01),
                Price = 50.00m
            };
            Ticket newTicket = null;
            this.mockTicketRepo.Setup(m => m.AddTicket(It.IsAny<Ticket>())).Callback<Ticket>
            (t => newTicket = t);


            Event @event = new Event()
            {
                EventID = viewModel.EventID,
                EventName = viewModel.EventName,
                DateTime = viewModel.EventDateTime,
                GeneralAdmissionPrice = viewModel.Price,
                OpenSeatingAvailable = true,
                Venue = new Venue() { Capacity = 100 }

            };
            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(@event);

            //act
            this.controller.PurchaseTicket(viewModel);
            //assert
            this.mockTicketRepo.Verify(m => m.AddTicket(It.IsAny<Ticket>()), Times.Never);
          
        }

        [Fact]
        public void ShouldNotPurchaseTicketEventSoldOut()
        {
            //arrange 
            PurchaseTicketViewModel viewModel = new PurchaseTicketViewModel()
            {
                EventID = 1,
                EventName = "Concert",
                EventDateTime = DateTime.Now.AddDays(1),
                Price = 50.00m
            };
            Ticket newTicket = null;
            this.mockTicketRepo.Setup(m => m.AddTicket(It.IsAny<Ticket>())).Callback<Ticket>
            (t => newTicket = t);


            Event @event = new Event()
            {
                EventID = viewModel.EventID,
                EventName = viewModel.EventName,
                DateTime = viewModel.EventDateTime,
                GeneralAdmissionPrice = viewModel.Price,
                OpenSeatingAvailable = true,
                Venue = CreateVenueWithSeat(1)

            };
            //the only ticket (capacity 1) is already sold
            Ticket soldTicket = new Ticket() { Event = @event };
            @event.Tickets.Add(soldTicket);
            this.mockTicketRepo.Setup(m => m.GetAllTickets()).Returns(new List<Ticket> { soldTicket });
            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(@event);

            //act
            this.controller.PurchaseTicket(viewModel);
            //assert
            this.mockTicketRepo.Verify(m => m.AddTicket(It.IsAny<Ticket>()), Times.Never);

        }

    }
}
