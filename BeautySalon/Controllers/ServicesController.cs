
using BeautySalon.Data;
using BeautySalon.Models;
using BeautySalon.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ServicesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CloudinaryService _cloudinaryService;

    public ServicesController(ApplicationDbContext context, CloudinaryService cloudinaryService)
    {
        _context = context;
        _cloudinaryService = cloudinaryService;
    }
    public async Task<IActionResult> Index()    
    {
        var services =
        await _context.Services
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(services);
    }
}
