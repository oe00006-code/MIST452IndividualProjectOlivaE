namespace SP26ConcertMVCEdwards.ViewModels
{
    public class PurchaseTicketViewModel
    {
        public int EventID { get; set; }
        public string EventName { get; set; }
        public DateTime EventDateTime { get; set; }
        public decimal Price { get; set; }
        public string VenueName { get; set; }
        public List<int> SelectedSeatIDs { get; set; } = new List<int>();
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
