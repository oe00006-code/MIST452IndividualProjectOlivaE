using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibraryEdwards
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }
        [Required]
        public string EventName { get; set; }
        public DateTime? DateTime { get; set; }
        [Required]
        public bool OpenSeatingAvailable { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        public decimal GeneralAdmissionPrice { get; set; }

        //behind the scenes, VenueID
        [Required]
        public Venue Venue { get; set; }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
        public List<Artist> Artists { get; set; } = new List<Artist>();
        public List<SeatPrice> SeatPrices { get; set; } = new List<SeatPrice>();

        public Event(Venue venue, string eventName, DateTime? dateTime, bool openSeatingAvailable, decimal generalAdmissionPrice)
        {
            
            this.Venue = venue;
            this.EventName = eventName;
            this.DateTime = dateTime; 
            this.OpenSeatingAvailable = openSeatingAvailable;
            this.GeneralAdmissionPrice = generalAdmissionPrice;

        }

        public Event()
        {

        }
    }
}
