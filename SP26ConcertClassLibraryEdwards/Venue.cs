using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibraryEdwards
{
    public class Venue
    {
        //Auto incremented PK
        [Key]
        public int VenueID { get; set; }
        [Required]
        public string? VenueName { get; set; }
        [Required]
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set;}
        [Required]
        public string City { get; set; }
        [Required]
        public string State { get; set; }
        [Required]
        [DataType(DataType.PostalCode)]
        public string PostalCode { get; set; }
        [Required]
        public string Country { get; set; }

        public List<Event> Events {  get; set; } = new List<Event>();
        public List<Section> Sections { get; set; } = new List<Section>();
        //many = list 
        //list = null or empty

        //Helper Property
        public string AddressFriendlyName
        {
            get
            {
                return AddressLine1 + " " + AddressLine2 + " " + City + ", " + State + " " + PostalCode + " " + Country;
            }
        }

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        [Required]
        public VenueType VenueType { get; set; }

        [Required]
        public int Capacity { get; set; }

        //Constructor - initializes - Creates a NEW Object

        public Venue(string venueName, string addressLine1, string? addressLine2, string city, string state, string postalCode, string country,VenueType venueType, int capacity )
        { 
            this.VenueName = venueName;
            this.AddressLine1 = addressLine1;
            this.AddressLine2 = addressLine2;
            this.City = city;
            this.State = state;
            this.PostalCode = postalCode;
            this.Country = country;
            this.VenueType = venueType;
            this.Capacity = capacity;
        
        }

        //EF - Entity Framework
        //Classes -> Tables
        //ORM - object relational mapper 

        public Venue()
        {

        }
           

    }//end class

    public enum VenueType
    {
        Indoor,
        Outdoor
    }
      

}//end namespace 
