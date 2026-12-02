using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data.Migrations;

namespace SP26ConcertMVCEdwards.Models
{
    public interface ITicketRepo
    {
        public int AddTicket(Ticket ticket);
        public List<Ticket> GetAllTickets();
    }
}
