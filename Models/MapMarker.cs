namespace SP26ConcertMVCEdwards.Models
{
    public class MapMarker
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Label { get; set; }
        public int ID { get; set; }

        public MapMarker(decimal latitude, decimal longitude, string label, int id)
        {
            this.Latitude = latitude;
            this.Longitude = longitude;
            this.Label = label;
            this.ID = id;
        }
    }
}
