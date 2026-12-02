namespace SP26ConcertMVCEdwards.Models
{
    public class DataPoint
    {
        public string Label { get; set; }
        public decimal Y { get; set; }
        public int ID { get; set; }
        public DataPoint(string label, decimal y, int id)
        {
            Label = label;
            Y = y;
            ID = id;
        }
    }
}
