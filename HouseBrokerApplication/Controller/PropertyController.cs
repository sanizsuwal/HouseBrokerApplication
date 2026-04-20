using HouseBrokerApplication.Data;
using HouseBrokerApplication.Models;
using HouseBrokerApplication.Services;
using HouseBrokerApplication.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

public class PropertyController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly CommissionService _commissionService;


    public PropertyController(CommissionService commissionService,UserManager<ApplicationUser> userManager,ApplicationDbContext context, IMemoryCache cache)
    {
        _userManager = userManager;
        _context = context;
        _commissionService = commissionService;
        _cache = cache;
    }
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PropertyVM model)
    {
        var user = await _userManager.GetUserAsync(User);
        //var role = roles.FirstOrDefault();
        if (ModelState.IsValid)
        {
            string imagePath = null;

            if (model.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);

                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                imagePath = "/images/" + fileName;
            }

            var commissionAmount = await _commissionService.CalculateCommission(model.Price);

            var newProperty = new PropertyListing
            {
                PropertyType = model.PropertyType,
                Location = model.Location,
                Price = model.Price,
                Features = model.Features,
                Description=model.Description,
                BrokerName = user.FullName??"",
                BrokerContact = user.Email ?? "",
                CommissionAmount= commissionAmount,
                ImageUrl = imagePath
            };

            //Save to db
            _context.PropertyListings.Add(newProperty);
            await _context.SaveChangesAsync();

            return Redirect("/Home/Index");
        }

        return View(model);
    }

    private async Task<PropertyListing?> GetPropertyById(int id)
    {
        return await _context.PropertyListings.FindAsync(id);
    }
    public async Task<IActionResult> Details(int id)
    {
        var property = await GetPropertyById(id);

        if (property == null)
            return NotFound();

        return View(property);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var property = await GetPropertyById(id);

        if (property == null)
            return NotFound();

        var model = new PropertyVM
        {
            Id = property.Id,
            PropertyType = property.PropertyType,
            Location = property.Location,
            Price = property.Price,
            Features = property.Features,
            Description = property.Description,
            ImageUrl=property.ImageUrl
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PropertyVM model)
    {
        if (ModelState.IsValid)
        {
            var property = await _context.PropertyListings.FindAsync(model.Id);

            var commissionAmount = await _commissionService.CalculateCommission(model.Price);

            if (property == null)
                return NotFound();

            property.PropertyType = model.PropertyType;
            property.Location = model.Location;
            property.Price = model.Price;
            property.Features = model.Features;
            property.CommissionAmount = commissionAmount;
            property.Description = model.Description;

            //image update
            if (model.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);

                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                // delete old image file
                if (!string.IsNullOrEmpty(property.ImageUrl))
                {
                    string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", property.ImageUrl.TrimStart('/'));

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                property.ImageUrl = "/images/" + fileName;
            }

            await _context.SaveChangesAsync();

            return Redirect("/Home/Index");
        }

        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var property = await GetPropertyById(id);

        if (property == null)
            return NotFound();

        return View(property);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        var property = await _context.PropertyListings.FindAsync(id);

        if (property != null)
        {
            _context.PropertyListings.Remove(property);
            await _context.SaveChangesAsync();
        }

        return Redirect("/Home/Index");
    }

}
