using HouseBrokerApplication.Data;
using HouseBrokerApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseBrokerApplication.Services
{
    public class CommissionService
    {
        private readonly ApplicationDbContext _context;

        public CommissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> CalculateCommission(decimal price)
        {
            var rule = await _context.Set<CommissionRule>()
                .FirstOrDefaultAsync(r =>
                    price >= r.MinPrice &&
                    (r.MaxPrice == null || price <= r.MaxPrice));

            if (rule == null)
                return 0;

            return (price * rule.Rate) / 100;
        }
    }
}