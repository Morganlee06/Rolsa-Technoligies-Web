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
    public class InstallationsRequestsController : Controller
    {
        private readonly ApplicationDbContext _context; //  Creates a private local version of the database

        public InstallationsRequestsController(ApplicationDbContext context)
        {
            _context = context; // Sets the local database to _context
        }

        [Authorize] // Only allows logged in users to access the page 
        // GET: InstallationsRequests
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin")) // Checks if the users role is an admin
            {
                return View(await _context.InstallationsRequest.ToListAsync()); // Allows admins to see all installations
            }
            else // If the user is not an admin run the code inside the else statment
            {
                string user = User.Identity.Name; // Get the current logged in users username (email)

                var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == user); // Find the current users full data

                var currentUserId = currentUser.Id; // From the full data get the current users Id

                var installationRequestData = await _context.InstallationsRequest.Where(h => h.UserId == currentUserId).ToListAsync(); // Filter installations by user ID

                return View(installationRequestData); // Return filtered installations for current user
            }
        }

        [Authorize]
        // GET: InstallationsRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) // Checks if id is null
            {
                return NotFound(); // If true, return error page
            }

            var installationsRequest = await _context.InstallationsRequest
                .FirstOrDefaultAsync(m => m.Id == id); // Find the installation request using the id
            if (installationsRequest == null) // If no installation is found
            {
                return NotFound(); // Return error page
            }

            return View(installationsRequest); // Return the details view
        }

        [Authorize]
        // GET: InstallationsRequests/Create
        public IActionResult Create()
        {
            return View(); // Return the create view
        }

        [Authorize]
        // POST: InstallationsRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UserId,Product,FirstName,LastName,PhoneNumber,Email,Address,Date")] InstallationsRequest installationsRequest)
        {
            string userName = User.Identity.Name; // Get the current user's username
            var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName); // Find full user info

            if (currentUser == null) // If user not found
            {
                return Unauthorized(); // Return unauthorized error
            }

            installationsRequest.UserId = currentUser.Id; // Set the user ID on the request

            // Prevent selection of a past date
            if (installationsRequest.Date < DateTime.Today) // Check if selected date is before today
            {
                ModelState.AddModelError("Date", "The installation date cannot be in the past."); // Return error if true
            }

            ModelState.Remove("userID"); // Remove validation for userID

            // Check if user already has a booking for this date
            var existingBooking = await _context.InstallationsRequest
                .Where(r => r.UserId == currentUser.Id && r.Date == installationsRequest.Date)
                .FirstOrDefaultAsync(); // Checks if user already booked same date

            if (existingBooking != null) // If a booking already exists
            {
                ModelState.AddModelError("Date", "You already have an installation booked on this date."); // Return error
            }

            if (ModelState.IsValid) // If model state is valid
            {
                _context.Add(installationsRequest); // Add the new installation request to the database
                await _context.SaveChangesAsync(); // Save changes
                return RedirectToAction(nameof(Index)); // Redirect to Index page
            }

            return View(installationsRequest); // Return view with validation errors
        }

        [Authorize]
        // GET: InstallationsRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) // Check if id is null
            {
                return NotFound(); // Return error page
            }

            var installationsRequest = await _context.InstallationsRequest.FindAsync(id); // Find installation by ID
            if (installationsRequest == null) // Check if null
            {
                return NotFound(); // Return error page
            }
            return View(installationsRequest); // Return the edit view
        }

        [Authorize]
        // POST: InstallationsRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,Product,FirstName,LastName,PhoneNumber,Email,Address,Date")] InstallationsRequest installationsRequest)
        {
            if (id != installationsRequest.Id) // Check if ids do not match
            {
                return NotFound(); // Return error
            }

            var userName = User.Identity.Name; // Get current username
            var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName); // Find user info

            if (currentUser == null) // If user is not found
            {
                return Unauthorized(); // Return unauthorized
            }

            installationsRequest.UserId = currentUser.Id; // Set userId

            // Prevent selection of a past date
            if (installationsRequest.Date < DateTime.Today) // If date is before today
            {
                ModelState.AddModelError("Date", "The installation date cannot be in the past."); // Return error
            }

            // Check for duplicate booking on same date (excluding current request)
            bool alreadyBooked = await _context.InstallationsRequest
                .AnyAsync(i => i.UserId == currentUser.Id &&
                               i.Date.Date == installationsRequest.Date.Date &&
                               i.Id != installationsRequest.Id); // Exclude current one

            if (alreadyBooked) // If user already has a booking for the selected date
            {
                ModelState.AddModelError("Date", "You already have another installation booked on this date."); // Show error
            }

            ModelState.Remove("userID"); // Remove userID from validation

            if (ModelState.IsValid) // If model is valid
            {
                try
                {
                    _context.Update(installationsRequest); // Update the request
                    await _context.SaveChangesAsync(); // Save changes
                }
                catch (DbUpdateConcurrencyException) // Catch update errors
                {
                    if (!InstallationsRequestExists(installationsRequest.Id)) // Check if still exists
                    {
                        return NotFound(); // Return error
                    }
                    else
                    {
                        throw; // Throw if unknown error
                    }
                }
                return RedirectToAction(nameof(Index)); // Redirect to Index
            }

            return View(installationsRequest); // Return view with validation errors
        }

        [Authorize]
        // GET: InstallationsRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) // If id is null
            {
                return NotFound(); // Return error page
            }

            var installationsRequest = await _context.InstallationsRequest
                .FirstOrDefaultAsync(m => m.Id == id); // Find request by ID

            if (installationsRequest == null) // If not found
            {
                return NotFound(); // Return error
            }

            return View(installationsRequest); // Return delete confirmation view
        }

        [Authorize]
        // POST: InstallationsRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var installationsRequest = await _context.InstallationsRequest.FindAsync(id); // Find request
            if (installationsRequest != null) // If exists
            {
                _context.InstallationsRequest.Remove(installationsRequest); // Remove from database
            }

            await _context.SaveChangesAsync(); // Save changes
            return RedirectToAction(nameof(Index)); // Redirect to Index
        }

        private bool InstallationsRequestExists(int id)
        {
            return _context.InstallationsRequest.Any(e => e.Id == id); // Check if request exists
        }
    }
}
