using System.Diagnostics.Tracing;
using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data;

namespace SP26ConcertMVCEdwards.Models
{
    public class EventRepo : IEventRepo
    {
        private ApplicationDbContext database;

        public EventRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public int AddEvent(Event @event)
        {
            this.database.Events.Add(@event);
            this.database.SaveChanges();

            return @event.EventID;
        }

        public void DeleteEvent(Event @event)
        {
            this.database.Events.Remove(@event);
            this.database.SaveChanges();
        }

        public void EditEvent(Event @event)
        {
            this.database.Events.Update(@event);
            this.database.SaveChanges();
        }

        public Event FindEvent(int eventID)
        {
            return this.database.Events
                .Include(e => e.Venue)
                .Include(e => e.Artists)
                .Include(e => e.Tickets)
                .Where(e => e.EventID == eventID)
                .FirstOrDefault();
        }

        public List<Event> GetAllEvents()
        {
            return database.Events
            .Include(e => e.Artists).ThenInclude(a => a.Genres)
            .Include(e => e.Venue)
            .Include(e => e.Tickets)
            .ToList();
        }
    }
}
