using Microsoft.AspNetCore.Mvc;
using Rolsa_Technologies.Models;

namespace Rolsa_Technologies.Controllers
{
    public class CarbonFootprintCalculatorsController : Controller
    {
        // GET: CarbonFootprintCalculators/Index (Landing page)
        public IActionResult Index()
        {
            return View(); // Returns the index page
        }

        // GET: CarbonFootprintCalculators/Calculate (Form page)
        public IActionResult Calculate()
        {
            return View(); // Returns the calculate page
        }

        // POST: CarbonFootprintCalculators/Calculate (Process result)
        [HttpPost] // Handles HTTP POST requests (form submissions)
        [ValidateAntiForgeryToken] // Protects against Cross-Site Request Forgery attacks
        public IActionResult Calculate(CarbonFootprintCalculator model) // Method runs when form is submitted 
        {
            if (ModelState.IsValid) // Checks if model state is valid
            {
                double totalCO2 = 0; // Starts the user's CO2 emissions at 0

                // Emission factors (kg CO2 per unit)
                double electricityFactor = 0.233; // Each unit of electricity produces 0.233 kg of CO2
                double gasFactor = 5.3; // Each unit of gas produces 5.3 kg of CO2
                double petrolFactor = 0.411; // Each unit of petrol produces 0.411 kg of CO2
                double dieselFactor = 0.471; // Each unit of diesel produces 0.471 kg of CO2
                double electricFactor = 0.110; // Each unit used by electric vehicles produces 0.110 kg of CO2
                double wasteFactor = 1.8; // Each unit of waste contributes 1.8 kg of CO2
                double dietFactor = 0; // Currently not used, can be used to calculate diet-related CO2


                // Vehicle emissions
                switch (model.VehicleType.ToLower()) // Checks the vehicle type
                {
                    case "petrol": totalCO2 += model.MilesDriven * petrolFactor; break; // Add petrol emissions
                    case "diesel": totalCO2 += model.MilesDriven * dieselFactor; break; // Adds diesel emissions 
                    case "electric": totalCO2 += model.MilesDriven * electricFactor; break; // Adds electric emissions
                }

                // Diet emissions
                switch (model.DietType.ToLower()) // Checks diet type
                {
                    case "carnivore": dietFactor = 6.5; break; // Setting the emissions of a carnivore diet
                    case "vegetarian": dietFactor = 3.9; break; // Setting the emissions of a vegetarian diet
                    case "vegan": dietFactor = 2.9; break; // Setting the emissions of a vegan diet
                }

                // Add all emissions
                totalCO2 += model.ElectricityUsage * electricityFactor; // Adds electricity usage to the total CO2 emissions
                totalCO2 += model.GasUsage * gasFactor; // Adds gas usage to the total CO2 emissions
                totalCO2 += model.WasteGenerated * wasteFactor; // Adds waste generated to the total CO2 emissions
                totalCO2 += (dietFactor * 1000) / 12; // yearly to monthly

                ViewBag.CarbonResult = totalCO2; // Gets the total CO2 emissions

                // Advice based on result
                if (totalCO2 < 600) // Checks if the user's total CO2 is less than 600
                {
                    ViewBag.AdviceHeading = "Great job! Your carbon footprint is low."; // Displays message telling the user they did a good job
                    ViewBag.Advice = new List<string> // Creates a new list to provide the user with advice
                    {
                        "Keep up the good work with your current habits.", // Displays advice based on the user's result
                        "Consider sharing your green tips with others.",
                        "You might explore further renewable energy options."
                    };
                }
                else if (totalCO2 < 1200)
                {
                    ViewBag.AdviceHeading = "You're doing okay, but there's room to improve."; // Displays message telling the user their CO2 emissions are okay
                    ViewBag.Advice = new List<string> // Creates a new list to provide the user with advice
                    {
                        "Try reducing car journeys or switching to electric transport.", // Displays advice based on the user's result
                        "Switch to energy-efficient appliances if possible.",
                        "Reduce meat consumption a few days per week."
                    };
                }
                else
                {
                    ViewBag.AdviceHeading = "Your footprint is high — let’s work on that!"; // Displays message telling the user their carbon footprint is high
                    ViewBag.Advice = new List<string> // Creates a new list to provide the user with advice
                    {
                        "Consider installing solar panels or switching to green energy.", // Displays advice based on the user's result
                        "Use public transport or carpool to reduce emissions.",
                        "Switch to a plant-based diet or reduce waste generation."
                    };
                }

                return View(model); // Returns the result
            }

            return View(model); // Displays form with validation errors
        }
    }
}
