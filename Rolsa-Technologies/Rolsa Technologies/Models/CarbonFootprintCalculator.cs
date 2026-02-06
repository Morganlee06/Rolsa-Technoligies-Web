using System.ComponentModel.DataAnnotations;

namespace Rolsa_Technologies.Models
{
    public class CarbonFootprintCalculator
    {

        [Key] // Ensures entity framework treats it as a uniqe Id
        public int Id { get; set; } // Primary Key

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Electricity Usage (kWh Per Month)")] // Changes the display name
        public double ElectricityUsage { get; set; } // The amount of electricity the user used in a month 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Gas Usage (Therms Per Month)")] // Changes the display name
        public double GasUsage { get; set; } // The amount of gas the user used in a month 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Miles Driven Per Month")] // Changes the display name
        public double MilesDriven { get; set; } // The amount of miles the user driven in a month 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Vehicle Type")] // Changes the display name
        public string VehicleType { get; set; } // The users veichle type e.g. petrol, diesel, electric

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Diet Type")] // Changes the display name
        public string DietType { get; set; } // The users diet type e.g. carnivore, vegiterian, vegan 

        [Required] // Ensures feild isnt left empty
        [Display(Name = "Waste Generated (kg Per Month)")] // Changes the display name
        public double WasteGenerated { get; set; } // The amount of waste the user generated in a month

    }
}
