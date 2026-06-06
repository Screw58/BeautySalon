
using BeautySalon.Data;
using BeautySalon.Models;
using BeautySalon.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static BeautySalon.Helpers.ClassHelpers;

public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservationsController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        var reservations =
            await _context.Reservations
                .Include(x => x.Service)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.ReservationDate)
                .ToListAsync();

        return View(reservations);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create(
        int serviceId)
    {
        var service =
            await _context.Services
                .FirstOrDefaultAsync(x =>
                    x.Id == serviceId &&
                    x.IsActive);

        if (service == null)
        {
            return NotFound();
        }

        var model =
            new ReservationCreateViewModel
            {
                ServiceId = service.Id,
                ServiceName = service.Name,
                ServiceDescription = service.Description,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                ImageUrl = service.ImageUrl,
                Date = DateTime.Today.AddDays(1)
            };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    ReservationCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        var selectedTime =
            TimeSpan.Parse(model.Time);

        var reservationDate =
            model.Date.Date.Add(selectedTime);

        var service = await _context.Services.FirstOrDefaultAsync(x => x.Id == model.ServiceId);

        var reservation =
            new Reservation
            {
                ServiceId = model.ServiceId,
                ReservationDate = reservationDate,
                UserId = userId,
                Status = ReservationStatus.Pending,
                Notes = string.Empty,
                ServicePrice = service.Price
            };

        _context.Reservations.Add(
            reservation);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAvailableHours(
    int serviceId,
    DateTime date)
    {
        var service =
            await _context.Services
                .FirstOrDefaultAsync(x => x.Id == serviceId);

        if (service == null)
        {
            return Json(new List<string>());
        }

        var dayReservations =
            await _context.Reservations
                .Include(x => x.Service)
                .Where(x =>
                    x.ReservationDate.Date == date.Date &&
                    x.Status != ReservationStatus.Cancelled &&
                    x.Status != ReservationStatus.Rejected)
                .ToListAsync();

        var availableHours = new List<string>();

        var openHour = new TimeSpan(8, 0, 0);
        var closeHour = new TimeSpan(18, 0, 0);

        for (var time = openHour;
             time < closeHour;
             time = time.Add(new TimeSpan(0, 30, 0)))
        {
            var start = date.Date.Add(time);

            var end =
                start.AddMinutes(
                    service.DurationMinutes);

            if (end.TimeOfDay > closeHour)
            {
                continue;
            }

            bool conflict =
                dayReservations.Any(r =>
                {
                    var existingStart =
                        r.ReservationDate;

                    var existingEnd =
                        existingStart.AddMinutes(
                            r.Service.DurationMinutes);

                    return start < existingEnd
                           &&
                           end > existingStart;
                });

            if (!conflict)
            {
                availableHours.Add(
                    start.ToString("HH:mm"));
            }
        }

        return Json(availableHours);
    }
}
