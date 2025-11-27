using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using TechnoCinema.Data;
using TechnoCinema.Models;

namespace TechnoCinema.Controllers
{
    public class BuyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BuyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Buy/Index/{showtimeId}
        [HttpGet]
        public IActionResult Index(int id)  // id = showtime Id
        {
            var showtime = _context.Showtimes
                .AsNoTracking()
                .FirstOrDefault(s => s.Id == id);

            if (showtime == null)
                return NotFound();

            // Get the Room by name matching showtime.Saal
            var room = _context.Rooms
                .Include(r => r.Seats)
                .AsNoTracking()
                .FirstOrDefault(r => r.Name == showtime.Saal);

            if (room == null)
                return NotFound();

            // Get booked seat ids for this movie + showtime combination
            var bookedSeatIds = _context.Tickets
                .Where(t => t.Movie.Title == showtime.Film && t.Room.Name == showtime.Saal && t.Id == showtime.Id)
                .SelectMany(t => t.Seats.Select(seat => seat.Id))
                .ToHashSet();

            // Build a list of seats annotated with booking status (pass to ViewBag or ViewData)
            var seatStatuses = room.Seats.Select(seat => new
            {
                Seat = seat,
                IsBooked = bookedSeatIds.Contains(seat.Id)
            }).ToList();

            ViewData["Showtime"] = showtime;
            ViewData["Seats"] = seatStatuses;

            return View();
        }

        // POST: /Buy/Index
        [HttpPost]
        public IActionResult Index(int showtimeId, int[] selectedSeatIds)
        {
            if (selectedSeatIds == null || selectedSeatIds.Length == 0)
            {
                ModelState.AddModelError("", "Please select at least one seat.");
                return RedirectToAction(nameof(Index), new { id = showtimeId });
            }

            var showtime = _context.Showtimes.FirstOrDefault(s => s.Id == showtimeId);
            if (showtime == null)
                return NotFound();

            var room = _context.Rooms
                .Include(r => r.Seats)
                .FirstOrDefault(r => r.Name == showtime.Saal);

            if (room == null)
                return NotFound();

            // Check if any seats have already been booked
            var bookedSeatIds = _context.Tickets
                .Where(t => t.Movie.Title == showtime.Film && t.Room.Name == showtime.Saal)
                .SelectMany(t => t.Seats.Select(seat => seat.Id))
                .ToList();

            var conflictSeats = bookedSeatIds.Intersect(selectedSeatIds).ToList();
            if (conflictSeats.Any())
            {
                ModelState.AddModelError("", "Some of the seats you selected have already been booked.");
                return RedirectToAction(nameof(Index), new { id = showtimeId });
            }

            // Create new ticket (booking)
            var ticket = new Ticket
            {
                Movie = _context.Movies.FirstOrDefault(m => m.Title == showtime.Film),
                Room = room,
                Seats = _context.Seats.Where(s => selectedSeatIds.Contains(s.Id)).ToList(),
                CreatedAt = DateTime.UtcNow,
                // Assign User here if you have authentication
            };

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return RedirectToAction(nameof(Confirm), new { id = ticket.Id });
        }

        // GET: /Buy/Confirm/{ticketId}
        public IActionResult Confirm(int id)
        {
            var ticket = _context.Tickets
                .Include(t => t.Movie)
                .Include(t => t.Room)
                .Include(t => t.Seats)
                .FirstOrDefault(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }
    }
}
