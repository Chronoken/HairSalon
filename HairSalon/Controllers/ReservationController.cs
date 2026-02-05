using HairSalon.Data;
using HairSalon.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ReservationController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Identity/Account");

            var reservations = await _context.Reservations
                .Where(r => r.UserId == user.Id)
                .Include(r => r.Service)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> Create(int? serviceId)
        {
            var services = await _context.Services.ToListAsync();
            ViewData["ServiceId"] = new SelectList(services, "Id", "Name", serviceId);

            var model = new Reservation
            {
                ReservationDate = DateTime.Now.AddHours(1)
            };

            if (serviceId.HasValue)
                model.ServiceId = serviceId.Value;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ServiceId,ReservationDate,Notes")] Reservation reservation)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Identity/Account");

            ModelState.Remove("UserId");

            if (reservation.ReservationDate <= DateTime.Now.AddMinutes(-1))
                ModelState.AddModelError("ReservationDate", "Data rezerwacji musi byc w przyszlosci");

            var service = await _context.Services.FindAsync(reservation.ServiceId);
            if (service == null)
                ModelState.AddModelError("ServiceId", "Wybrana usluga nie istnieje");

            if (ModelState.IsValid)
            {
                reservation.UserId = user.Id;
                reservation.Status = "Pending";
                reservation.CreatedDate = DateTime.Now;

                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var services = await _context.Services.ToListAsync();
            ViewData["ServiceId"] = new SelectList(services, "Id", "Name", reservation.ServiceId);
            return View(reservation);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Identity/Account");

            if (reservation.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            if (reservation.Status == "Approved" || reservation.Status == "Rejected")
            {
                TempData["Error"] = "Nie mozna edytowac zatwierdzonej lub odrzuconej rezerwacji";
                return RedirectToAction(nameof(Index));
            }

            var services = await _context.Services.ToListAsync();
            ViewData["ServiceId"] = new SelectList(services, "Id", "Name", reservation.ServiceId);
            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ServiceId,ReservationDate,Notes")] Reservation reservation)
        {
            if (id != reservation.Id)
                return NotFound();

            var existingReservation = await _context.Reservations.FindAsync(id);
            if (existingReservation == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Identity/Account");

            if (existingReservation.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            ModelState.Remove("UserId");

            if (reservation.ReservationDate <= DateTime.Now.AddMinutes(-1))
                ModelState.AddModelError("ReservationDate", "Data rezerwacji musi byc w przyszlosci");

            if (ModelState.IsValid)
            {
                try
                {
                    existingReservation.ServiceId = reservation.ServiceId;
                    existingReservation.ReservationDate = reservation.ReservationDate;
                    existingReservation.Notes = reservation.Notes;

                    _context.Update(existingReservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var services = await _context.Services.ToListAsync();
            ViewData["ServiceId"] = new SelectList(services, "Id", "Name", reservation.ServiceId);
            return View(reservation);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Service)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reservation == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Identity/Account");

            if (reservation.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return RedirectToAction("Login", "Identity/Account");

                if (reservation.UserId != user.Id && !User.IsInRole("Admin"))
                    return Forbid();

                reservation.Status = "Cancelled";
                _context.Update(reservation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
