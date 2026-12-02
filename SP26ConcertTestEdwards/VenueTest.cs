using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Moq;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Controllers;
using SP26ConcertMVCEdwards.Models;

namespace SP26ConcertTestEdwards
{
    public class VenueTest
    {
        //TDD - test driven dev

        //red
        //green5
        //refactor 


        [Fact]
        public void ShouldListAllVenues()
        {
            //AAA 

            //Arrange
            List<Venue> expectedVenues = new List<Venue>();
            expectedVenues.Add(new Venue("Test1", "TestAddress1", null, "City", "State", "Zip", "USA", VenueType.Indoor, 100));
            expectedVenues.Add(new Venue("Test2", "TestAddress2", null, "City", "State", "Zip", "USA", VenueType.Outdoor, 200));

            //Prepare an iVenueRepo
            //mock
            Mock<IVenueRepo> mockVenueRepo = new Mock<IVenueRepo>();

            //Prepare/setup GetAllVenues
            mockVenueRepo.Setup(m => m.GetAllVenues()).Returns(expectedVenues);

            //the controller also needs a ticket repo now (for the revenue chart); ListAllVenues doesn't use it
            Mock<ITicketRepo> mockTicketRepo = new Mock<ITicketRepo>();

            //Act
            VenueController controller = new VenueController(mockVenueRepo.Object, mockTicketRepo.Object);
            ViewResult result = controller.ListAllVenues() as ViewResult;
            List<Venue> actualVenues = result.Model as List<Venue>;

            //Assert
            Assert.Equal(expectedVenues.Count, actualVenues.Count);
        }

    }
}
