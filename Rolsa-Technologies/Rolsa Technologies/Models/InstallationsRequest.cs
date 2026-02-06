using System.ComponentModel.DataAnnotations;

namespace Rolsa_Technologies.Models
{
    public class InstallationsRequest
    {

        [Key] // Ensures entity framework treats it as a uniqe Id
        public int Id { get; set; }  // Primary Key

        [Required] // Ensures feild isnt left empty
        public string UserId { get; set; } // Foreign key to link to AspNetusers 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Product")] // Changes the display name
        public string Product { get; set; } // The product the user would like a consultation about

        [Required] // Ensures feild isnt left empty
        [StringLength(50)] // Limits users from enetering more than 50 charicters
        [Display(Name = "First Name")] // Changes the display name
        public string FirstName { get; set; } // The users First Name

        [Required] // Ensures feild isnt left empty
        [StringLength(50)] // Limits users from enetering more than 50 charicters
        [Display(Name = "Last Name")] // Changes the display name
        public string LastName { get; set; } // The users Last Name

        [Required] // Ensures feild isnt left empty
        [Phone] // Adds phone format validation
        [Display(Name = "Phone Number")] // Changes the display name
        public string PhoneNumber { get; set; } // The users Phone Number

        [Required] // Ensures feild isnt left empty
        [EmailAddress] // Adds email format validation
        [Display(Name = "Email Address")] // Changes the display name
        public string Email { get; set; } // The users Email Address

        [Required] // Ensures feild isnt left empty
        public string Address { get; set; } // The Users Address 

        [Required] // Ensures feild isnt left empty
        public DateTime Date { get; set; } // The date they would like the Consultation

    }
}
