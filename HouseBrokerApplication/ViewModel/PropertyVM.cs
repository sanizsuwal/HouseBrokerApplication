using System.ComponentModel.DataAnnotations;

namespace HouseBrokerApplication.ViewModel
{
    public class PropertyVM
    {
        public int Id { get; set; }

        [Required]
        public string PropertyType { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public decimal Price { get; set; }
        public decimal CommissionAmount { get; set; }
        [Required]
        public string Features { get; set; }
        [Required]
        public string Description { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }
        public string? BrokerName { get; set; }
        public string? BrokerContact { get; set; }
    }
}
