using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SP26ConcertMVCEdwards.ViewModels
{
    public class PurchaseTicketViewModel
    {
        //the only values the form sends back are EventID and SelectedSeatIDs
        public int EventID { get; set; }
        public List<int> SelectedSeatIDs { get; set; } = new List<int>();

        //display-only values: the controller fills these in from the database,
        //so they are skipped during validation (otherwise every purchase fails as "required")
        [ValidateNever]
        public string EventName { get; set; }
        [ValidateNever]
        public DateTime EventDateTime { get; set; }
        [ValidateNever]
        public decimal Price { get; set; }
        [ValidateNever]
        public string VenueName { get; set; }
        [ValidateNever]
        public List<SectionViewModel> Sections { get; set; } = new List<SectionViewModel>();

        public decimal TotalPrice => SelectedSeatIDs.Count * Price;
    }

    public class SectionViewModel
    {
        public int SectionID { get; set; }
        public string SectionName { get; set; }
        public List<RowViewModel> Rows { get; set; } = new List<RowViewModel>();
    }

    public class RowViewModel
    {
        public int RowID { get; set; }
        public string RowName { get; set; }
        public List<SeatViewModel> Seats { get; set; } = new List<SeatViewModel>();
    }

    public class SeatViewModel
    {
        public int SeatID { get; set; }
        public string SeatName { get; set; }
        public SeatStatus Status { get; set; }
        public bool IsAvailable => Status == SeatStatus.Available;
    }

    public enum SeatStatus
    {
        Available,
        Held,
        Sold
    }
}
