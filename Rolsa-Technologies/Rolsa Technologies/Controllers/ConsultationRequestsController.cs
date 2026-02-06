using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rolsa_Technologies.Data;
using Rolsa_Technologies.Models;

namespace Rolsa_Technologies.Controllers
{
    public class ConsultationRequestsController : Controller
    {
        private readonly ApplicationDbContext _context; //  Creates a private local version of the database

        public ConsultationRequestsController(ApplicationDbContext context)
        {
            _context = context; // Sets the local database to _context
        }

        [Authorize] // Only allows logged in users to access the page 
        // GET: ConsultationRequests
        public async Task<IActionResult> Index() 
        {
            if (User.IsInRole("Admin")) // Checks if the users role is an admin
            {
                return View(await _context.ConsultationRequest.ToListAsync()); // Allows admins to see all consultations
            }
            else // If the user is not an admin run the code inside the else statment
            {
                string user = User.Identity.Name; // Get the current logged in users username(email)

                var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == user); // Find the current users full data

                var currentUserId = currentUser.Id; // From the full data get the current users Id

                var consultationRequestData = await _context.ConsultationRequest.Where(h => h.UserId == currentUserId).ToListAsync(); // Filter by the userID

                return View(consultationRequestData); // Returns the consultation data
            }
                    
        }

        [Authorize]
        // GET: ConsultationRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) // Checks if the id is null
            {
                return NotFound(); // If it is return error page
            }

            var consultationRequest = await _context.ConsultationRequest
                .FirstOrDefaultAsync(m => m.Id == id); // Serches for a consultation with a matching Id  
            if (consultationRequest == null) // Checks if a consultation was found
            {
                return NotFound(); // If not return error page
            }

            return View(consultationRequest); // If found return the consultation
        }

        [Authorize]
        // GET: ConsultationRequests/Create
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        // POST: ConsultationRequests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UserId,Product,FirstName,LastName,PhoneNumber,Email,Address,Date")] ConsultationRequest consultationRequest)
        {
            string userName = User.Identity.Name; // Gets the current user's username
            var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName); // Finds the full user info using username

            if (currentUser == null) // Checks if cuurentUser is null
            {
                return Unauthorized(); // If user is not found return unauthorized response
            }

            consultationRequest.UserId = currentUser.Id; // Sets the UserId of the consultation to the current user

            // Prevent selection of a past date
            if (consultationRequest.Date < DateTime.Today)
            {
                ModelState.AddModelError("Date", "The consultation date cannot be in the past."); // Adds a model error if the date is in the past
            }

            // Check for duplicate bookings on the same date by this user
            bool alreadyBooked = await _context.ConsultationRequest
                .AnyAsync(c => c.UserId == currentUser.Id && c.Date.Date == consultationRequest.Date.Date); // Checks if user already booked the same date

            if (alreadyBooked)
            {
                ModelState.AddModelError("Date", "You already have a consultation booked for this date."); // Adds model error if already booked
            }

            ModelState.Remove("userID"); // Removes the UserID field from validation

            if (ModelState.IsValid) // Checks if the model state is valid
            {
                _context.Add(consultationRequest); // Adds the consultation request to the database
                await _context.SaveChangesAsync(); // Saves changes to the database
                return RedirectToAction(nameof(Index)); // Redirects user to the Index view after successful submission
            }

            return View(consultationRequest); // Returns the view again if there are errors
        }



        [Authorize]
        // GET: ConsultationRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) // Checks if Id is null 
            {
                return NotFound(); // If Id is null retyrn an error page 
            }

            var consultationRequest = await _context.ConsultationRequest.FindAsync(id); // Gets the consultation request by its Id
            if (consultationRequest == null) // Checks if the consultation reuest is null
            {
                return NotFound(); // If the consultation request is null return error page 
            }
            return View(consultationRequest); // Otherwise return the edit view
        }

        [Authorize]
        // POST: ConsultationRequests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,Product,FirstName,LastName,PhoneNumber,Email,Address,Date")] ConsultationRequest consultationRequest)
        {
            if (id != consultationRequest.Id) // Checks if id dose not equal the consultationRequest Id
            {
                return NotFound(); // If id dose not equal the consultationRequest Id return error page 
            }

            var userName = User.Identity.Name; // Gets the username database
            var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName); // Finds the current users username in the database

            if (currentUser == null) //  If current user is not found return an Unauthorized page
            {
                return Unauthorized();
            }

            consultationRequest.UserId = currentUser.Id; // Gets the current users Id

            // Prevent selection of a past date
            if (consultationRequest.Date < DateTime.Today) // Checks if the date the user is booking the consulatation for is less than or before today 
            {
                ModelState.AddModelError("Date", "The consultation date cannot be in the past."); // If the statment is true send an error 
            }

            // Prevent double-booking (excluding the current one being edited)
            bool alreadyBooked = await _context.ConsultationRequest // Serhces the database for a booking on the same date form the same user
                .AnyAsync(c => c.UserId == currentUser.Id
                            && c.Date.Date == consultationRequest.Date.Date
                            && c.Id != consultationRequest.Id); // exclude the current one

            if (alreadyBooked) // If the user already has a booking for the date they chose 
            {
                ModelState.AddModelError("Date", "You already have another consultation on this date."); // Send an error
            }

            ModelState.Remove("userID"); // Removes userID from model validation 

            if (ModelState.IsValid) // Checks if the model state is valid
            {
                try
                {
                    _context.Update(consultationRequest); // Updates the consultation request in the database
                    await _context.SaveChangesAsync(); // Saves the changes to the database
                }
                catch (DbUpdateConcurrencyException) // Catches concurrency errors if two users try to edit the same record
                {
                    if (!ConsultationRequestExists(consultationRequest.Id)) // Checks if the consultation still exists
                    {
                        return NotFound(); // If not found, return error page
                    }
                    else
                    {
                        throw; // If another error occurred, throw the exception
                    }
                }
                return RedirectToAction(nameof(Index)); // Redirects to the Index page if update is successful
            }

            return View(consultationRequest); // If the model state is invalid, return the form with validation errors

        }


        [Authorize]
        // GET: ConsultationRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) // Checks if id is null
            {
                return NotFound(); // If true, return error page
            }

            var consultationRequest = await _context.ConsultationRequest
                .FirstOrDefaultAsync(m => m.Id == id); // Finds the consultation by ID

            if (consultationRequest == null) // Checks if consultation is not found
            {
                return NotFound(); // If true, return error page
            }

            return View(consultationRequest); // If found, return the delete confirmation view
        }

        [Authorize]
        // POST: ConsultationRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consultationRequest = await _context.ConsultationRequest.FindAsync(id); // Finds the consultation by ID

            if (consultationRequest != null) // Checks if the consultation exists
            {
                _context.ConsultationRequest.Remove(consultationRequest); // Removes it from the database
            }

            await _context.SaveChangesAsync(); // Saves the deletion
            return RedirectToAction(nameof(Index)); // Redirects back to the Index page
        }

        private bool ConsultationRequestExists(int id)
        {
            return _context.ConsultationRequest.Any(e => e.Id == id); // Checks if a consultation with the given ID exists
        }
    }
}
