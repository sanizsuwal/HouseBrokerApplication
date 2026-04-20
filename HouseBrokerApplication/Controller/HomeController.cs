
using HouseBrokerApplication.Data;
using HouseBrokerApplication.Models;
using HouseBrokerApplication.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(UserManager<ApplicationUser> userManager,ApplicationDbContext context)
    {
        _context = context;
        _userManager = userManager;
    }


    [HttpGet]
    public async Task<IActionResult> Index(string searchLocation, string propertyType, decimal? maxPrice)
    {
        var user = await _userManager.GetUserAsync(User);
        var roles = await _userManager.GetRolesAsync(user);
        //string userRole = HttpContext?.Session?.GetString("Role");
        ViewBag.UserRole = roles.FirstOrDefault();

        var query = _context.PropertyListings.AsQueryable();
        if (ViewBag.UserRole == "Broker")
        {
            query = query.Where(x => x.BrokerContact == user.Email);
        }

        // Filter by location
        if (!string.IsNullOrEmpty(searchLocation))
        {
            query = query.Where(x => x.Location.Contains(searchLocation));
        }

        // Filter by property type
        if (!string.IsNullOrEmpty(propertyType))
        {
            query = query.Where(x => x.PropertyType == propertyType);
        }

        // Filter by price
        if (maxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= maxPrice.Value);
        }

        var result = await query.Select(x => new PropertyVM
        {
            Id = x.Id,
            PropertyType = x.PropertyType,
            Location = x.Location,
            Price = x.Price,
            BrokerName = x.BrokerName,
            BrokerContact = x.BrokerContact,
            ImageUrl = x.ImageUrl,
            CommissionAmount = x.CommissionAmount
        }).ToListAsync();

        return View(result);
    }
}

