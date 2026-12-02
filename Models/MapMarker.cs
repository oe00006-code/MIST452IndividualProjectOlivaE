namespace SP26ConcertMVCEdwards.Models
{
    public class MapMarker
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Label { get; set; }
        public int ID { get; set; }

        //pin color: pink = venue has upcoming events, gray = none
        public string Color { get; set; } = "gray";
        public int UpcomingEventCount { get; set; }
        //name + date of the soonest upcoming event (empty if none)
        public string NextEvent { get; set; } = "";

        public MapMarker(decimal latitude, decimal longitude, string label, int id)
        {
            this.Latitude = latitude;
            this.Longitude = longitude;
            this.Label = label;
            this.ID = id;
        }
    }
}
