namespace HouseBrokerApplication.Models
{
    public class CommissionRule
    {
        public int Id { get; set; }
        public decimal MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal Rate { get; set; }
    }
}
