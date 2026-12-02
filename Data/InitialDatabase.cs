using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Data
{
    //Fills the database with demo data when the app starts.
    //Every step only ADDS what is missing (matched by name), so it is safe to run on every startup:
    //a brand-new database gets everything, an existing one only gets the pieces it doesn't have yet.
    //All venues, artists and events are made up (no real/copyrighted names, no personal info).
    public class InitialDatabase
    {
        //scope
        public static void InitializeDatabase(IServiceProvider services)
        {
            ApplicationDbContext database = services.GetRequiredService<ApplicationDbContext>();
            UserManager<AppUser> userManager = services.GetRequiredService<UserManager<AppUser>>();
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            SeedRoles(roleManager);
            SeedUsers(userManager);
            SeedVenues(database);
            SeedSeatingLayouts(database);
            SeedGenresAndArtists(database);
            SeedEvents(database);
        }

        private static void SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            foreach (string roleName in new[] { "Customer", "Employee", "Admin" })
            {
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    roleManager.CreateAsync(new IdentityRole(roleName)).Wait();
                }
            }
        }

        private static void SeedUsers(UserManager<AppUser> userManager)
        {
            //test accounts: email doubles as the username, password = the part before @
            CreateUserIfMissing(userManager, "Test.Customer1@test.com", "Test.Customer1", "Test", "Customer", "Customer");
            CreateUserIfMissing(userManager, "Test.Employee1@test.com", "Test.Employee1", "Test", "Employee", "Employee");
            CreateUserIfMissing(userManager, "Test.Admin1@test.com", "Test.Admin1", "Test", "Admin", "Admin", "Employee");
        }

        private static void CreateUserIfMissing(UserManager<AppUser> userManager, string email, string password,
            string firstName, string lastName, params string[] roles)
        {
            if (userManager.FindByEmailAsync(email).Result != null)
            {
                return;
            }

            AppUser user = new AppUser(email, password, firstName, lastName);
            userManager.CreateAsync(user).Wait();
            userManager.AddToRolesAsync(user, roles).Wait();
        }

        private static void SeedVenues(ApplicationDbContext database)
        {
            //capacity is always (4 sections x 5 seats per row x rows), so the seating chart matches it
            List<Venue> venues = new List<Venue>
            {
                NewVenue("Riverside Music Hall",   "120 Riverfront Drive", "Morgantown", "WV", "26501", VenueType.Indoor,  100, 39.6295m, -79.9559m),
                NewVenue("Bayfront Amphitheater",  "800 Harbor Way",       "Tampa",      "FL", "33602", VenueType.Outdoor, 200, 27.9506m, -82.4572m),
                NewVenue("Steel City Ballroom",    "45 Forge Street",      "Pittsburgh", "PA", "15222", VenueType.Indoor,  160, 40.4406m, -79.9959m),
                NewVenue("Capitol Stage",          "300 Kanawha Avenue",   "Charleston", "WV", "25301", VenueType.Indoor,  120, 38.3498m, -81.6326m),
                NewVenue("Harbor Lights Pavilion", "12 Pier Road",         "Baltimore",  "MD", "21202", VenueType.Outdoor, 240, 39.2904m, -76.6122m),
            };

            foreach (Venue venue in venues)
            {
                if (!database.Venues.Any(v => v.VenueName == venue.VenueName))
                {
                    database.Venues.Add(venue);
                }
            }
            database.SaveChanges();
        }

        private static Venue NewVenue(string name, string address, string city, string state, string zip,
            VenueType type, int capacity, decimal latitude, decimal longitude)
        {
            Venue venue = new Venue(name, address, null, city, state, zip, "USA", type, capacity);
            venue.Latitude = latitude;
            venue.Longitude = longitude;
            return venue;
        }

        private static void SeedSeatingLayouts(ApplicationDbContext database)
        {
            List<Venue> venues = database.Venues
                .Include(v => v.Sections)
                .ThenInclude(section => section.Rows)
                .ThenInclude(row => row.Seats)
                .ToList();

            bool changed = false;
            foreach (Venue venue in venues)
            {
                if (venue.Sections.Any())
                {
                    continue;
                }

                //4 sections, 5 seats per row: enough rows to match the venue's capacity
                int rowsPerSection = Math.Max(1, venue.Capacity / (4 * 5));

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
                changed = true;
            }

            if (changed)
            {
                database.SaveChanges();
            }
        }

        private static void SeedGenresAndArtists(ApplicationDbContext database)
        {
            foreach (string genreName in new[] { "Country", "Rock", "Hip-Hop", "Pop", "Jazz", "Indie" })
            {
                if (!database.Genres.Any(g => g.Name == genreName))
                {
                    database.Genres.Add(new Genre(genreName));
                }
            }
            database.SaveChanges();

            //made-up artists and the genre(s) each one plays
            var artists = new[]
            {
                new { First = "Dakota", Last = "Rae",      Genres = new[] { "Country" } },
                new { First = "Jesse",  Last = "Hollow",   Genres = new[] { "Country", "Indie" } },
                new { First = "Nova",   Last = "Sterling", Genres = new[] { "Pop" } },
                new { First = "Kai",    Last = "Monroe",   Genres = new[] { "Hip-Hop", "Pop" } },
                new { First = "Marcus", Last = "Quill",    Genres = new[] { "Hip-Hop" } },
                new { First = "Riley",  Last = "Vance",    Genres = new[] { "Rock" } },
                new { First = "Theo",   Last = "Marsh",    Genres = new[] { "Rock", "Indie" } },
                new { First = "Lena",   Last = "Brooks",   Genres = new[] { "Jazz" } },
            };

            foreach (var a in artists)
            {
                Artist artist = database.Artists.Include(x => x.Genres)
                    .FirstOrDefault(x => x.FirstName == a.First && x.LastName == a.Last);
                if (artist == null)
                {
                    artist = new Artist(a.First, a.Last);
                    database.Artists.Add(artist);
                }

                foreach (string genreName in a.Genres)
                {
                    if (!artist.Genres.Any(g => g.Name == genreName))
                    {
                        artist.Genres.Add(database.Genres.First(g => g.Name == genreName));
                    }
                }
            }
            database.SaveChanges();
        }

        private static void SeedEvents(ApplicationDbContext database)
        {
            //Name, venue, date/time, price, artists, and how many demo tickets to pre-sell
            //(the two 2026 shows already happened, so the app has past events with sales too)
            var events = new[]
            {
                new { Name = "Spring Kickoff Show",    Venue = "Riverside Music Hall",   When = new DateTime(2026, 05, 05, 19, 0, 0), Price = 100m, Artists = new[] { "Riley Vance" },                 PreSold = 1 },
                new { Name = "Summer Sounds Night",    Venue = "Riverside Music Hall",   When = new DateTime(2026, 07, 07, 20, 0, 0), Price = 45m,  Artists = new[] { "Nova Sterling" },               PreSold = 1 },
                new { Name = "Gulf Coast Groove",      Venue = "Bayfront Amphitheater",  When = new DateTime(2026, 11, 14, 20, 20, 0), Price = 50m, Artists = new[] { "Lena Brooks" },                 PreSold = 0 },
                new { Name = "Country Concert",        Venue = "Riverside Music Hall",   When = new DateTime(2026, 12, 31, 20, 30, 0), Price = 80m, Artists = new[] { "Dakota Rae", "Jesse Hollow" },  PreSold = 0 },
                new { Name = "Steel City Rock Night",  Venue = "Steel City Ballroom",    When = new DateTime(2026, 12, 18, 21, 0, 0), Price = 65m,  Artists = new[] { "Riley Vance", "Theo Marsh" },   PreSold = 4 },
                new { Name = "Winter Jazz Lounge",     Venue = "Capitol Stage",          When = new DateTime(2027, 01, 16, 19, 30, 0), Price = 55m, Artists = new[] { "Lena Brooks" },                 PreSold = 3 },
                new { Name = "HipHop Concert",         Venue = "Bayfront Amphitheater",  When = new DateTime(2027, 01, 31, 22, 0, 0), Price = 200m, Artists = new[] { "Kai Monroe", "Marcus Quill" },  PreSold = 0 },
                new { Name = "Pop Hits Live",          Venue = "Harbor Lights Pavilion", When = new DateTime(2027, 02, 13, 20, 0, 0), Price = 90m,  Artists = new[] { "Nova Sterling", "Kai Monroe" }, PreSold = 6 },
                new { Name = "Indie Showcase",         Venue = "Steel City Ballroom",    When = new DateTime(2027, 03, 06, 20, 0, 0), Price = 35m,  Artists = new[] { "Theo Marsh", "Jesse Hollow" },  PreSold = 2 },
                new { Name = "Country Roads Festival", Venue = "Capitol Stage",          When = new DateTime(2027, 04, 10, 18, 0, 0), Price = 75m,  Artists = new[] { "Dakota Rae", "Jesse Hollow" },  PreSold = 5 },
                new { Name = "Bayfront Beats",         Venue = "Bayfront Amphitheater",  When = new DateTime(2027, 04, 24, 21, 0, 0), Price = 60m,  Artists = new[] { "Marcus Quill" },                PreSold = 3 },
                new { Name = "Harbor Rock Fest",       Venue = "Harbor Lights Pavilion", When = new DateTime(2027, 05, 22, 17, 0, 0), Price = 120m, Artists = new[] { "Riley Vance", "Theo Marsh" },   PreSold = 4 },
                new { Name = "Riverside Pop Party",    Venue = "Riverside Music Hall",   When = new DateTime(2027, 06, 12, 20, 0, 0), Price = 70m,  Artists = new[] { "Nova Sterling" },               PreSold = 2 },
            };

            AppUser customer = database.AppUsers.FirstOrDefault(u => u.Email == "Test.Customer1@test.com");

            foreach (var e in events)
            {
                Venue venue = database.Venues.First(v => v.VenueName == e.Venue);

                Event @event = database.Events.Include(x => x.Artists)
                    .FirstOrDefault(x => x.EventName == e.Name);
                bool isNew = @event == null;
                if (isNew)
                {
                    @event = new Event(venue, e.Name, e.When, false, e.Price);
                    database.Events.Add(@event);
                }

                //attach the event's artists (skips any already attached)
                foreach (string fullName in e.Artists)
                {
                    string[] parts = fullName.Split(' ');
                    Artist artist = database.Artists.First(a => a.FirstName == parts[0] && a.LastName == parts[1]);
                    if (!@event.Artists.Any(a => a.ArtistID == artist.ArtistID))
                    {
                        @event.Artists.Add(artist);
                    }
                }

                //demo ticket sales, only for events created in this run (so they're never added twice)
                if (isNew && customer != null && e.PreSold > 0)
                {
                    List<Seat> openSeats = database.Seats
                        .Where(s => s.Row.Section.Venue.VenueID == venue.VenueID)
                        .OrderBy(s => s.SeatID)
                        .Take(e.PreSold)
                        .ToList();

                    foreach (Seat seat in openSeats)
                    {
                        database.Tickets.Add(new Ticket(customer, @event, true, e.Price, seat));
                    }
                }
            }
            database.SaveChanges();
        }
    }
}
