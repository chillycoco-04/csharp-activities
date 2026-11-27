using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbrantesRegistrationForm.Models
{
    public class User
    {
           // Personal Info
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public DateTime Birthdate { get; set; }
            public int Age { get; set; }
            public string Gender { get; set; }
            public string CivilStatus { get; set; }
            public string Citizenship { get; set; }

            // Address
            public string Street { get; set; }
            public string Barangay { get; set; }
            public string Municipality { get; set; }
            public string Province { get; set; }
            public string Country { get; set; }
            public string ZipCode { get; set; }

            // Contact
            public string ContactNumber { get; set; }
            public string Email { get; set; }

            // Emergency
            public string EmergencyPerson { get; set; }
            public string EmergencyContact { get; set; }

            // Physical
            public string Height { get; set; }
            public string Weight { get; set; }
            public string BloodType { get; set; }
            public string Religion { get; set; }
            public string Language { get; set; }

            // Parents
            public string FatherName { get; set; }
            public string FatherOccupation { get; set; }
            public string MotherName { get; set; }
            public string MotherOccupation { get; set; }

            // Account
            public string Username { get; set; }
            public string Password { get; set; }
        }
    
}
