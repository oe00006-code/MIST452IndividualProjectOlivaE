using System.ComponentModel.DataAnnotations;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.ViewModels
{
    public class SearchEventsViewModel
    {
        //declare inputs

        [DataType(DataType.Date)]
        public DateTime? DateTime { get; set; }
        public string? EventName { get; set; }
        public int? ArtistID { get; set; }
        public int? GenreID { get; set; }
        public int? VenueID { get; set; }

        //result
        public List<Event> SearchResult { get; set; }
    }
}
