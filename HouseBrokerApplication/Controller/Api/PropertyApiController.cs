using HouseBrokerApplication.Data;
using HouseBrokerApplication.Models;
using HouseBrokerApplication.Services;
using HouseBrokerApplication.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

[Route("api/[controller]")]
[ApiController]
public class PropertyApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly CommissionService _commissionService;
    private readonly IMemoryCache _cache;

    public PropertyApiController(IMemoryCache cache, CommissionService commissionService,ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
        _commissionService = commissionService;
        _cache = cache;
    }

    // Get All property list
    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        string cacheKey = "all_properties";

        if (!_cache.TryGetValue(cacheKey, out List<PropertyListing>? properties))
        {
            properties = await _context.PropertyListings.ToListAsync();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5), // cache for 5 min
                SlidingExpiration = TimeSpan.FromMinutes(2)
            };

            _cache.Set(cacheKey, properties, cacheOptions);
        }

        return Ok(properties);
    }

    // Get Property By Id
    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        string cacheKey = $"property_{id}";

        if (!_cache.TryGetValue(cacheKey, out PropertyListing? property))
        {
            property = await _context.PropertyListings.FindAsync(id);

            if (property == null)
                return NotFound();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            };

            _cache.Set(cacheKey, property, cacheOptions);
        }

        return Ok(property);
    }

    //Create Property
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] PropertyVM model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.GetUserAsync(User);

        var commissionAmount = await _commissionService.CalculateCommission(model.Price);

        var property = new PropertyListing
        {
            PropertyType = model.PropertyType,
            Location = model.Location,
            Price = model.Price,
            Features = model.Features,
            Description = model.Description,
            BrokerName = user?.FullName ?? "",
            BrokerContact = user?.Email ?? "",
            CommissionAmount = commissionAmount
        };

        _context.PropertyListings.Add(property);
        await _context.SaveChangesAsync();
        _cache.Remove("all_properties");
        return Ok(property);
    }

    // Update property

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PropertyVM model)
    {
        var property = await _context.PropertyListings.FindAsync(id);

        if (property == null)
            return NotFound();

        property.PropertyType = model.PropertyType;
        property.Location = model.Location;
        property.Price = model.Price;
        property.Features = model.Features;
        property.Description = model.Description;

        property.CommissionAmount = await _commissionService.CalculateCommission(model.Price);

        await _context.SaveChangesAsync();
        _cache.Remove("all_properties");
        _cache.Remove($"property_{id}");
        return Ok(property);
    }

    // Delete property

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var property = await _context.PropertyListings.FindAsync(id);

        if (property == null)
            return NotFound();

        _context.PropertyListings.Remove(property);
        await _context.SaveChangesAsync();
        _cache.Remove("all_properties");
        _cache.Remove($"property_{id}");
        return Ok("Deleted successfully");
    }

}