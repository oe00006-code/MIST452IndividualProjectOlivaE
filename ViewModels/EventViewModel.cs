using System.ComponentModel.DataAnnotations;
using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.ViewModels
{
    public class EventViewModel
    {
        public int EventID { get; set; }
        [Required]
        public string EventName { get; set; }
        [Required]
        [Display(Name = "Date/Time")]
        public DateTime? DateTime { get; set; }
        [Required]
        public bool OpenSeatingAvailable { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        public decimal? GeneralAdmissionPrice { get; set; }

        //behind the scenes, VenueID
        [Required]
        public int VenueID { get; set; }
    }
}
