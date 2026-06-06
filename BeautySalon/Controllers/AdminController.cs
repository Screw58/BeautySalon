using BeautySalon.Data;
using BeautySalon.Models;
using BeautySalon.Services;
using BeautySalon.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static BeautySalon.Helpers.ClassHelpers;

namespace BeautySalon.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CloudinaryService _cloudinaryService;

        public AdminController(ApplicationDbContext context, CloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<IActionResult> Reservations(int page = 1)
        {
            const int pageSize = 10;

            var reservations =
                await _context.Reservations
                    .Include(x => x.Service)
                    .Include(x => x.User)

                    // najpierw oczekujące
                    .OrderBy(x =>
                        x.Status == ReservationStatus.Pending
                            ? 0
                            : 1)

                    // później malejąco po dacie
                    .ThenByDescending(x => x.ReservationDate)

                    .ToListAsync();

            var totalCount =
                reservations.Count;

            var items =
                reservations
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

            var model =
                new AdminReservationsViewModel
                {
                    Reservations = items,

                    CurrentPage = page,

                    TotalPages =
                        (int)Math.Ceiling(
                            totalCount / (double)pageSize)
                };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveReservation(int id)
        {
            var reservation =
                await _context.Reservations
                    .FirstOrDefaultAsync(
                        x => x.Id == id);

            if (reservation == null)
                return NotFound();

            reservation.Status =
                ReservationStatus.Approved;

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Reservations));
        }

        [HttpPost]
        public async Task<IActionResult> RejectReservation(RejectReservationViewModel model)
        {
            var reservation =
                await _context.Reservations
                    .FirstOrDefaultAsync(
                        x => x.Id == model.ReservationId);

            if (reservation == null)
                return NotFound();

            reservation.Status =
                ReservationStatus.Rejected;

            reservation.Notes =
                model.Reason;

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Reservations));
        }

        [HttpPost]
        public async Task<IActionResult> CancelReservation( int reservationId, string note)
        {
            var reservation =
                await _context.Reservations
                    .FirstOrDefaultAsync(
                        x => x.Id == reservationId);

            if (reservation == null)
            {
                return NotFound();
            }

            reservation.Status =
                ReservationStatus.Cancelled;

            reservation.Notes = note;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Reservations));
        }

        public async Task<IActionResult> Calendar(DateTime? startDate)
        {
            var weekStart = startDate?.Date  ?? DateTime.Today;

            while (weekStart.DayOfWeek == DayOfWeek.Saturday ||
                   weekStart.DayOfWeek == DayOfWeek.Sunday)
            {
                weekStart =
                    weekStart.AddDays(-1);
            }

            while (weekStart.DayOfWeek != DayOfWeek.Monday)
            {
                weekStart = weekStart.AddDays(-1);
            }

            var weekEnd =  weekStart.AddDays(6);

            var reservations =
                await _context.Reservations
                    .Include(x => x.Service)
                    .Include(x => x.User)

                    .Where(x =>
                        x.ReservationDate >= weekStart &&
                        x.ReservationDate < weekEnd)

                    .OrderBy(x => x.ReservationDate)

                    .ToListAsync();

            var model =
                new AdminCalendarViewModel
                {
                    WeekStart = weekStart,
                    WeekEnd = weekEnd,
                    Reservations = reservations
                };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ReservationDetails(int id)
        {
            var reservation =
                await _context.Reservations
                    .Include(x => x.Service)
                    .Include(x => x.User)
                    .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return PartialView("_ReservationDetails", reservation);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Services()
        {
            var services = await _context.Services
                .OrderBy(x => x.Name)
                .ToListAsync();

            return View(services);
        }
        public IActionResult CreateService()
        {
            return View("ServiceForm",
                new ServiceFormViewModel());
        }
        public async Task<IActionResult> EditService(int id)
        {
            var service =
                await _context.Services
                    .FirstOrDefaultAsync(
                        x => x.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            var model =
                new ServiceFormViewModel
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description,
                    Price = service.Price,
                    DurationMinutes =
                        service.DurationMinutes,
                    ImageUrl = service.ImageUrl,
                    IsActive = service.IsActive
                };

            return View(
                "ServiceForm",
                model);
        }
        [HttpPost]
        public async Task<IActionResult> SaveService(ServiceFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "ServiceForm",
                    model);
            }

            string imageUrl =
                model.ImageUrl;

            if (model.Image != null)
            {
                imageUrl =
                    await _cloudinaryService
                        .UploadImageAsync(
                            model.Image);
            }

            if (model.Id == 0)
            {
                var service =
                    new Service
                    {
                        Name = model.Name,
                        Description =
                            model.Description,
                        Price = model.Price,
                        DurationMinutes =
                            model.DurationMinutes,
                        ImageUrl = imageUrl,
                        IsActive = true
                    };

                _context.Services.Add(service);
            }
            else
            {
                var service =
                    await _context.Services
                        .FindAsync(model.Id);

                service.Name =
                    model.Name;

                service.Description =
                    model.Description;

                service.Price =
                    model.Price;

                service.DurationMinutes =
                    model.DurationMinutes;

                service.ImageUrl =
                    imageUrl;

                service.IsActive = model.IsActive;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Services));
        }
        [HttpPost]
        public async Task<IActionResult> ToggleServiceActivity(int id)
        {
            var service =
                await _context.Services
                    .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            service.IsActive = !service.IsActive;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Services));
        }
    }

}
