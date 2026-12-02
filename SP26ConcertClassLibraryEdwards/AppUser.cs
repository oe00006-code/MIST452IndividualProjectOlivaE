using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SP26ConcertClassLibraryEdwards
{
    public class AppUser : IdentityUser
    {
        //PK = ID datatype GUID
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        
        public string? City { get; set; }
        
        public string? State { get; set; }
       
        [DataType(DataType.PostalCode)]
        public string? PostalCode { get; set; }
   
        public string? Country { get; set; }

        public string? AddressFriendlyName
        {
            get
            {
                if(AddressLine1 == null && City == null)
                {
                    return "N/A";
                }
                return AddressLine1 + " " + AddressLine2 + " " + City + ", " + State + " " + PostalCode + " " + Country;
            }
        }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();

        public AppUser(string email, string password, string firstName, string lastName)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.UserName = email;
            this.Email = email;
            //PW are stored as hashes=variable lengh input -> fixded length output 
            PasswordHasher<AppUser> hasher = new PasswordHasher<AppUser>();
            this.PasswordHash = hasher.HashPassword(this, password);
            //GUID = globally unique identifier, 8-4-4-12
            this.SecurityStamp = new Guid().ToString();
           
        }

        public AppUser()
        {

        }
    }
}
