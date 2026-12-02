using Azure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Data
{
    public class InitialDatabase
    {
        //scope
        public static void InitializeDatabase(IServiceProvider services)
        {
            ApplicationDbContext database = services.GetService<ApplicationDbContext>();
            UserManager<AppUser> userManager = services.GetService<UserManager<AppUser>>();
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            if (!database.RoleClaims.Any())
            {
                var role = new IdentityRole("Customer");
                roleManager.CreateAsync(role).Wait();

                role = new IdentityRole("Employee");
                roleManager.CreateAsync(role).Wait();

                role = new IdentityRole("Admin");
                roleManager.CreateAsync(role).Wait();
            }

            //Venue 
            //methid signature
            //name, number and order of parameters 
            //method overloading 

            //Variables
            //Declaration
            //Instantiation

            if (!database.AppUsers.Any())
            {
                AppUser customer = new AppUser("Test.Customer1@test.com", "Test.Customer1", "Olivia", "Edwards");
                userManager.CreateAsync(customer).Wait();
                userManager.AddToRoleAsync(customer, "Customer").Wait();

                customer = new AppUser("Test.Employee1@test.com", "Test.Employee1", "Penelope", "Edwards");
                userManager.CreateAsync(customer).Wait();
                userManager.AddToRoleAsync(customer, "Employee").Wait();

                customer = new AppUser("Test.Admin1@test.com", "Test.Admin1", "Maya", "Edwards");
                userManager.CreateAsync(customer).Wait();
                userManager.AddToRolesAsync(customer, new List<string> { "Admin", "Employee" } ).Wait();
            }

            if(!database.Venues.Any()) 
            {
                Venue venue = new Venue("Venue1", "AddressLine1", null, "Morgantown", "WV", "26501", "USA", VenueType.Indoor, 100);
                database.Venues.Add(venue);

                Venue venue2 = new Venue("Venue2", "AddressLine1", null, "Tampa", "FL", "56789", "USA", VenueType.Indoor, 200);
                database.Venues.Add(venue2);

                database.SaveChanges();
            }

            SeedSeatingLayouts(database);

            if(!database.Events.Any())
            {
                //LINQ = language integrated query
                Venue venue = database.Venues.Where(v => v.VenueName == "Venue1").First();
                Event @event = new Event(venue, "Event 1", new DateTime(2026, 05, 05), false, 100m);
                database.Events.Add(@event);
                @event = new Event(venue, "Event 2", new DateTime(2026, 07, 07), false, 0);
                database.Events.Add(@event);

                database.SaveChanges();
            }

            if (!database.Tickets.Any())
            {
                AppUser customer = database.AppUsers.Where(a => a.Email == "Test.Customer1@test.com").First();
                Event @event = database.Events.First();
                Ticket ticket = new Ticket(customer, @event, true, 100m);
                database.Tickets.Add(ticket);

                @event = database.Events.Where(e => e.EventName == "Event2").First();

                ticket = new Ticket(customer, @event, true, 200);
                database.Tickets.Add(ticket);

                database.SaveChanges() ;
            }

        }

        private static void SeedSeatingLayouts(ApplicationDbContext database)
        {
            List<Venue> venues = database.Venues
                .Include(v => v.Sections)
                .ThenInclude(section => section.Rows)
                .ThenInclude(row => row.Seats)
                .ToList();

            foreach (Venue venue in venues)
            {
                if (venue.Sections.Any())
                {
                    continue;
                }

                int rowsPerSection = venue.VenueName == "Venue2" ? 10 : 5;

                for (int sectionNumber = 1; sectionNumber <= 4; sectionNumber++)
                {
                    Section section = new Section($"Section {sectionNumber}")
                    {
                        Venue = venue
                    };
                    venue.Sections.Add(section);

                    for (int rowNumber = 1; rowNumber <= rowsPerSection; rowNumber++)
                    {
                        Row row = new Row(section, $"{rowNumber}");
                        section.Rows.Add(row);

                        for (int seatNumber = 1; seatNumber <= 5; seatNumber++)
                        {
                            Seat seat = new Seat(row, $"{seatNumber}");
                            row.Seats.Add(seat);
                        }
                    }
                }
            }

            if (venues.Any(venue => venue.Sections.Any()))
            {
                database.SaveChanges();
            }
        }
    }
}
