using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Models
{
    public interface IEventRepo
    {
        public List<Event> GetAllEvents();
        public int AddEvent(Event @event);
        public Event FindEvent(int eventID);
        public void EditEvent(Event @event); 
        public void DeleteEvent(Event @event);
    }
}
