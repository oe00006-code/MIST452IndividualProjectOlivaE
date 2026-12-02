using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    public class EventTest
    {
        private Mock<IEventRepo> mockEventRepo;
        private Mock<IArtistRepo> mockArtistRepo;
        //mock the INTERFACE (IVenueRepo), not the class (VenueRepo): Moq can't build a fake VenueRepo
        //because its constructor needs a real database
        private Mock<IVenueRepo> mockVenueRepo;
        private Mock<IGenreRepo> mockGenreRepo;
        private EventController controller;

        public EventTest()
        {
            this.mockEventRepo = new Mock<IEventRepo>();
            this.mockArtistRepo = new Mock<IArtistRepo>();
            this.mockVenueRepo = new Mock<IVenueRepo>();
            this.mockGenreRepo = new Mock<IGenreRepo>();

            //default: empty lists, so the dropdowns can always be built
            //(a test can override any of these with its own Setup)
            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(new List<Event>());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());

            this.controller = new EventController(mockEventRepo.Object, mockArtistRepo.Object, mockVenueRepo.Object, mockGenreRepo.Object);
        }

        //all error messages the controller added to ModelState
        private IEnumerable<string> ErrorMessages()
        {
            return this.controller.ModelState.SelectMany(x => x.Value.Errors).Select(e => e.ErrorMessage);
        }


        [Fact]
        public void ShouldSearchEvents()
        {
            //AAA

            //Arrange 
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            //viewModel.EventName = " ConTRY";
            viewModel.DateTime = new DateTime(2026, 05, 01);
            //viewModel.ArtistID = 1;
            //viewModel.VenueID = 1;


            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m=>m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());

            //Act
            this.controller.SearchEventsResult(viewModel);

            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }
        [Fact]
        public void ShouldSearchEventsByEventName()
        {
            //AAA

            //Arrange 
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            viewModel.EventName = " CountrY";
            //viewModel.DateTime = new DateTime(2026, 05, 01);
            //viewModel.ArtistID = 1;
            //viewModel.VenueID = 1;


            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());

            //Act
            this.controller.SearchEventsResult(viewModel);

            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }
        [Fact]
        public void ShouldSearchEventsByArtist()
        {
            //AAA

            //Arrange 
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            //viewModel.EventName = " ConTRY";
            //viewModel.DateTime = new DateTime(2026, 05, 01);
            viewModel.ArtistID = 1;
            //viewModel.VenueID = 1;


            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());

            //Act
            this.controller.SearchEventsResult(viewModel);

            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }
        [Fact]
        public void ShouldSearchEventsByGenre()
        {
            //AAA

            //Arrange 
            int expected = 1;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            //viewModel.EventName = " ConTRY";
            //viewModel.DateTime = new DateTime(2026, 05, 01);
            //viewModel.ArtistID = 1;
            //viewModel.VenueID = 1;
            viewModel.GenreID = 1;


            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());

            //Act
            this.controller.SearchEventsResult(viewModel);

            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }
        [Fact]
        public void ShouldSearchEventsByVenue()
        {
            //AAA

            //Arrange 
            int expected = 3;
            SearchEventsViewModel viewModel = new SearchEventsViewModel();
            //viewModel.EventName = " ConTRY";
            //viewModel.DateTime = new DateTime(2026, 05, 01);
            //viewModel.ArtistID = 1;
            viewModel.VenueID = 1;


            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockArtistRepo.Setup(m => m.GetAllArtists()).Returns(new List<Artist>());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(new List<Venue>());
            this.mockGenreRepo.Setup(m => m.GetAllGenres()).Returns(new List<Genre>());


            //Act
            this.controller.SearchEventsResult(viewModel);

            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        public List<Event> CreateMockEvents()
        {
            List<Event> events = new List<Event>();
            Venue venue = new Venue("Venue1", "Add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100);
            venue.VenueID = 1;
            events.Add(new Event(venue, "Event1", new DateTime(2026, 05, 01, 07, 00, 00), false, 100));
            events.Add(new Event(venue, "Event2", new DateTime(2026, 06, 01, 08, 00, 00), false, 100));
            events.Add(new Event(venue, "Country Music Festival", null, false, 100));

            venue = new Venue("Venue2", "Add1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100);
            venue.VenueID = 2;
            Event @event = new Event(venue, "NewEvent", null, true, 100);
            Artist olivia = new Artist("Olivia", "Edwards");
            olivia.ArtistID = 1;
            Genre genre = new Genre("HipHop");
            genre.GenreID = 1; 
            olivia.Genres.Add(genre);
            @event.Artists.Add(olivia);

            events.Add(@event);

            @event = new Event(venue, "NewEvent", null, true, 100);
            olivia = new Artist("Joe", "Smith");
            olivia.ArtistID = 2;
            @event.Artists.Add(olivia);

            return events;
        }

        public List<Venue> CreateMockVenues()
        {
            List<Venue> venues = new List<Venue>();
            Venue venue = new Venue();
            venue.VenueID = 1;
            venues.Add(venue);

            venue = new Venue();
            venue.VenueID = 2;
            venues.Add(venue);

            return venues;
        }

        [Fact] //happy path
        public void ShouldAddEvent()
        {
            //arrange
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = DateTime.Today.AddDays(1);
            viewModel.OpenSeatingAvailable = true;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            Event @event = null;
            this.mockEventRepo.Setup(m => m.AddEvent(It.IsAny<Event>())).Callback<Event>(e => @event = e);

            //act or action, what we want to test
            this.controller.AddEvent(viewModel);


            //assert: the event was saved once, with the values from the form
            this.mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Once);
            Assert.NotNull(@event);
            Assert.Equal(viewModel.EventName, @event.EventName);
            Assert.Equal(viewModel.DateTime, @event.DateTime);
            Assert.Equal(viewModel.VenueID, @event.Venue.VenueID);
        }

        [Fact]
        public void ShouldNotAddEventDuplicate()
        {
            //arrange: same venue and same date/time as "Event1" in CreateMockEvents
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = new DateTime(2026, 05, 01, 07, 00, 00);
            viewModel.OpenSeatingAvailable = true;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            Event @event = null;
            this.mockEventRepo.Setup(m => m.AddEvent(It.IsAny<Event>())).Callback<Event>(e => @event = e);

            //act or action, what we want to test
            this.controller.AddEvent(viewModel);


            //assert
            this.mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Never);
            Assert.Null(@event);
            Assert.Contains("An event at this location and date/time already exists!", ErrorMessages());
        }

        [Fact]
        public void ShouldNotAddEventPast()
        {
            //arrange: yesterday
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = DateTime.Now.AddDays(-1);
            viewModel.OpenSeatingAvailable = true;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());

            Event @event = null;
            this.mockEventRepo.Setup(m => m.AddEvent(It.IsAny<Event>())).Callback<Event>(e => @event = e);

            //act or action, what we want to test 
            this.controller.AddEvent(viewModel);


            //assert
            this.mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Never);
            Assert.Null(@event);

            Assert.Contains("This date/time is in the past!", ErrorMessages());
          
        }

        [Fact]
        public void ShouldNotAddEventInvaildData()
        {
            //arrange
            EventViewModel viewModel = new EventViewModel();
            List<ValidationResult> results = new List<ValidationResult>();

            //act
            bool isVaild = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), results);

            //assert
            Assert.False(isVaild);
            Assert.Equal("The EventName field is required.", results.First().ErrorMessage);
        }

        [Fact]
        public void ShouldEditEvent()
        {
            //arrange
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = DateTime.Now.AddDays(1);
            viewModel.OpenSeatingAvailable = true;
            viewModel.EventID = 1;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(CreateMockEvents());
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());


            Venue venue = new Venue("Test", "Line1", "Line2", "C", "S", "Z", "C", VenueType.Outdoor, 100);

            venue.VenueID = 1;

            Event existing = new Event(venue, "TestEvent", DateTime.Now.AddDays(2), true, 10m);
            existing.EventID = 1; 


            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(existing);

            //act or action, what we want to test 
            this.controller.EditEvent(viewModel);


            //assert: the existing event was updated and saved once
            this.mockEventRepo.Verify(m => m.EditEvent(It.IsAny<Event>()), Times.Once);
            Assert.Equal(viewModel.EventName, existing.EventName);
            Assert.Equal(viewModel.DateTime, existing.DateTime);
            Assert.Equal(viewModel.VenueID, existing.Venue.VenueID);
            Assert.Equal(viewModel.OpenSeatingAvailable, existing.OpenSeatingAvailable);

        }
        [Fact]
        public void ShouldNotEditEventDuplicate()
        {
            //arrange
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventName = "Test";
            viewModel.VenueID = 1;
            viewModel.DateTime = DateTime.Now.AddDays(1);
            viewModel.OpenSeatingAvailable = true;
            viewModel.EventID = 1;

            
            this.mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(CreateMockVenues());


            Venue venue = new Venue("Test", "Line1", "Line2", "C", "S", "Z", "C", VenueType.Outdoor, 100);

            venue.VenueID = 1;

            Event existing = new Event(venue, "TestEvent", DateTime.Now.AddDays(2), true, 10m);
            existing.EventID = 1;

            //a DIFFERENT event already booked at the same venue and the exact time we're moving to
            Event existing2 = new Event(venue, "TestEvent2", viewModel.DateTime, true, 10m);
            existing2.EventID = 2;

            this.mockEventRepo.Setup(m => m.GetAllEvents()).Returns(new List<Event> { existing, existing2 });
            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(existing);

            //act or action, what we want to test
            this.controller.EditEvent(viewModel);


            //assert
            this.mockEventRepo.Verify(m => m.EditEvent(It.IsAny<Event>()), Times.Never);
            Assert.Contains("An event at this location and date/time already exists!", ErrorMessages());




        }

        [Fact]
        public void ShouldDeleteEvent()
        {
            //arrange
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = 1;


            Venue venue = new Venue("Test", "Line1", "Line2", "C", "S", "Z", "C", VenueType.Outdoor, 100);

            venue.VenueID = 1;

            Event existing = new Event(venue, "TestEvent", DateTime.Now.AddDays(1), false, 10m);
            existing.EventID = 1;

            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(existing);

            //act or action, what we want to test 
            this.controller.DeleteEvent(viewModel);


            //assert
            this.mockEventRepo.Verify(m => m.DeleteEvent(existing), Times.Once);
            this.mockEventRepo.Verify(m => m.DeleteEvent(It.IsAny<Event>()), Times.Once);


        }
        [Fact]
        public void ShouldNotDeleteEventEventPast()
        {
            //arrange
           
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = 1;

            Venue venue = new Venue("Test", "Line1", "Line2", "C", "S", "Z", "C", VenueType.Outdoor, 100);

            venue.VenueID = 1;

            Event existing = new Event(venue, "TestEvent", new DateTime(2026, 01, 01), false, 10m);
            existing.EventID = 1;

            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(existing);

            //act or action, what we want to test 
            this.controller.DeleteEvent(viewModel);


            //assert
            this.mockEventRepo.Verify(m => m.DeleteEvent(It.IsAny<Event>()), Times.Never);

        }

        [Fact]
        public void ShouldNotDeleteEventTicketsSold()
        {
            //arrange
           
            EventViewModel viewModel = new EventViewModel();
            viewModel.EventID = 1;

            Venue venue = new Venue("Test", "Line1", "Line2", "C", "S", "Z", "C", VenueType.Outdoor, 100);

            venue.VenueID = 1;

            Event existing = new Event(venue, "TestEvent", DateTime.Now.AddDays(2), false, 10m);
            existing.EventID = 1;

            existing.Tickets.Add(new Ticket(new AppUser(), existing, true, 100m));

            this.mockEventRepo.Setup(m => m.FindEvent(viewModel.EventID)).Returns(existing);

            //act or action, what we want to test 
            this.controller.DeleteEvent(viewModel);


            //assert
            this.mockEventRepo.Verify(m => m.DeleteEvent(It.IsAny<Event>()), Times.Never);

        }
    }

}
