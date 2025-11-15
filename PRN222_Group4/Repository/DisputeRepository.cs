using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN222_Group3.Helper;
using PRN222_Group3.Models;

namespace PRN222_Group3.Repository
{

    public class DisputeRepository
    {
        private CloneEbayDbContext _context;

        public DisputeRepository()
        {
            _context = new CloneEbayDbContext();
        }


        public async Task<PaginatedResult<Dispute>> GetDisputes(string? status, DateTime? startDate, DateTime? endDate, int page, int limit)
        {
            _context = new CloneEbayDbContext();
            var query = _context.Disputes.AsQueryable();


            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(d => d.Status == status);
            }

            int totalRecords = await query.CountAsync();

            var items = await query
                .Include(d => d.Order)
                .Include(d => d.RaisedByNavigation)
                .Where(d => (startDate == null || d.Order.OrderDate >= startDate) &&
                            (endDate == null || d.Order.OrderDate <= endDate))
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return new PaginatedResult<Dispute>
            {
                Items = items,
                TotalCount = totalRecords,
                PageNumber = page,
                PageSize = limit
            };
        }


    }
}

