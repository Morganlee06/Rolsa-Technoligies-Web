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
    public class EnergyUsageTrackersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnergyUsageTrackersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize] // Restricts access to logged in users
        public async Task<IActionResult> Index(DateTime? from, DateTime? to)
        {
            string user = User.Identity.Name;
            var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == user);
            var currentUserId = currentUser.Id;

            var entries = _context.EnergyUsageTracker.Where(e => e.UserId == currentUserId);

            if (from.HasValue)
                entries = entries.Where(e => e.DateRecorded >= from.Value);

            if (to.HasValue)
                entries = entries.Where(e => e.DateRecorded <= to.Value);

            var userEnergyData = await entries.OrderBy(e => e.DateRecorded).ToListAsync();

            var avgUsage = userEnergyData.Any()
                ? userEnergyData.Average(e => e.ElectricityUsage + e.GasUsage)
                : 0;

            ViewBag.Average = avgUsage;
            ViewBag.Recommendations = GetAdvice(avgUsage);

            return View(userEnergyData);
        }

        private List<string> GetAdvice(double avg)
        {
            if (avg < 20) return new List<string> {
                "You're doing well! Keep it up.",
                "Maybe track usage weekly for even more accuracy."
            };
            if (avg < 40) return new List<string> {
                "Turn off unused appliances.",
                "Check insulation and reduce heating/cooling."
            };
            return new List<string> {
                "Consider switching to energy-efficient lighting.",
                "Use smart meters or timers to manage usage.",
                "Explore solar panels or renewable energy."
            };
        }

        [Authorize]
        // GET: EnergyUsageTrackers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var energyUsageTracker = await _context.EnergyUsageTracker.FirstOrDefaultAsync(m => m.Id == id);
            if (energyUsageTracker == null) return NotFound();

            return View(energyUsageTracker);
        }

        [Authorize]
        // GET: EnergyUsageTrackers/Create
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        // POST: EnergyUsageTrackers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UserId,ElectricityUsage,GasUsage,DateRecorded")] EnergyUsageTracker energyUsageTracker)
        {
            string userName = User.Identity.Name;
            var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.UserName == userName);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            energyUsageTracker.UserId = currentUser.Id;

            if (energyUsageTracker.DateRecorded > DateTime.Now)
            {
                ModelState.AddModelError("DateRecorded", "The date and time cannot be in the future.");
            }


            bool alreadyLogged = await _context.EnergyUsageTracker
    .AnyAsync(e => e.UserId == energyUsageTracker.UserId && e.DateRecorded == energyUsageTracker.DateRecorded);

            if (alreadyLogged)
            {
                ModelState.AddModelError("DateRecorded", "You've already logged usage for this date.");
            }


            ModelState.Remove("userID");

            if (ModelState.IsValid)
            {
                _context.Add(energyUsageTracker);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(energyUsageTracker);
        }


        [Authorize]
        // GET: EnergyUsageTrackers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var energyUsageTracker = await _context.EnergyUsageTracker.FindAsync(id);
            if (energyUsageTracker == null) return NotFound();

            return View(energyUsageTracker);
        }

        [Authorize]
        // POST: EnergyUsageTrackers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,ElectricityUsage,GasUsage,DateRecorded")] EnergyUsageTracker energyUsageTracker)
        {
            if (id != energyUsageTracker.Id) return NotFound();

            if (energyUsageTracker.DateRecorded > DateTime.Today)
            {
                ModelState.AddModelError("DateRecorded", "The date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(energyUsageTracker);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EnergyUsageTrackerExists(energyUsageTracker.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(energyUsageTracker);
        }


        [Authorize]
        // GET: EnergyUsageTrackers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var energyUsageTracker = await _context.EnergyUsageTracker.FirstOrDefaultAsync(m => m.Id == id);
            if (energyUsageTracker == null) return NotFound();

            return View(energyUsageTracker);
        }

        [Authorize]
        // POST: EnergyUsageTrackers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var energyUsageTracker = await _context.EnergyUsageTracker.FindAsync(id);
            if (energyUsageTracker != null)
            {
                _context.EnergyUsageTracker.Remove(energyUsageTracker);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EnergyUsageTrackerExists(int id)
        {
            return _context.EnergyUsageTracker.Any(e => e.Id == id);
        }
    }
}
