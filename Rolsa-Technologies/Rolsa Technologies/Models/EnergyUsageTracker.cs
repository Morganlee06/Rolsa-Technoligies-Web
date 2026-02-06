using System.ComponentModel.DataAnnotations;

namespace Rolsa_Technologies.Models
{
    public class EnergyUsageTracker
    {

        [Key] // Ensures entity framework treats it as a uniqe Id
        public int Id { get; set; } // Primary Key

        [Required] // Ensures feild isnt left empty
        public string UserId { get; set; } // Foreign key to link to AspNetusers 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Electricity Usage (kWh Per Month)")] // Changes the display name
        public double ElectricityUsage { get; set; } // The amount of electricity the user used in a month 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Gas Usage (Therms Per Month)")] // Changes the display name
        public double GasUsage { get; set; } // The amount of gas the user used in a month

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Date Recorded")] // Changes the display name
        public DateTime DateRecorded { get; set; } // The date they want to record the log

    }
}
