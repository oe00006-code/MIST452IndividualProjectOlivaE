using Microsoft.EntityFrameworkCore;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data;

namespace SP26ConcertMVCEdwards.Models
{
    public class TicketRepo : ITicketRepo
    {
        private ApplicationDbContext database;
        public TicketRepo(ApplicationDbContext database)
        {
            this.database = database;
        }
        public int AddTicket(Ticket ticket)
        {
            this.database.Tickets.Add(ticket);
            this.database.SaveChanges();
            return ticket.TicketID;
        }

        public List<Ticket> GetAllTickets()
        {
            return this.database.Tickets
                .Include(t => t.AppUser)
                .Include(t => t.Event).ThenInclude(e => e.Venue)
                .Include(t => t.Seat).ThenInclude(s => s.Row).ThenInclude(r => r.Section)
                .ToList();
        }
    }
}
