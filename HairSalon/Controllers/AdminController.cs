using HairSalon.Data;
using HairSalon.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var stats = new AdminDashboardViewModel
            {
                TotalReservations = await _context.Reservations.CountAsync(),
                PendingReservations = await _context.Reservations.CountAsync(r => r.Status == "Pending"),
                ApprovedReservations = await _context.Reservations.CountAsync(r => r.Status == "Approved"),
                CancelledReservations = await _context.Reservations.CountAsync(r => r.Status == "Cancelled"),
                TotalServices = await _context.Services.CountAsync(),
                RecentReservations = await _context.Reservations
                    .Include(r => r.User)
                    .Include(r => r.Service)
                    .OrderByDescending(r => r.CreatedDate)
                    .Take(10)
                    .ToListAsync()
            };

            return View(stats);
        }

        public async Task<IActionResult> Reservations(string? status)
        {
            IQueryable<Reservation> query = _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Service)
                .OrderByDescending(r => r.CreatedDate);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(r => r.Status == status);

            return View(await query.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveReservation(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            if (reservation.Status == "Pending")
            {
                reservation.Status = "Approved";
                _context.Update(reservation);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Reservations));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectReservation(int id, string? reason)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            if (reservation.Status == "Pending")
            {
                reservation.Status = "Rejected";
                if (!string.IsNullOrEmpty(reason))
                    reservation.Notes = $"Powod odrzucenia: {reason}";

                _context.Update(reservation);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Reservations));
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        public int ApprovedReservations { get; set; }
        public int CancelledReservations { get; set; }
        public int TotalServices { get; set; }
        public List<Reservation>? RecentReservations { get; set; }
    }
}
