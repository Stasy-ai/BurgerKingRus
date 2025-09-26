using BurgerKingRus.Data;
using BurgerKingRus.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public class RepairService : IRepairService
    {
        public async Task<List<RepairRequest>> GetRepairRequestsAsync()
        {
            using var context = new AppDbContext();
            return await context.RepairRequests
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<List<RepairRequest>> GetRepairRequestsAsync(string statusFilter)
        {
            using var context = new AppDbContext();
            var query = context.RepairRequests.AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Все статусы")
            {
                query = query.Where(r => r.Status == statusFilter);
            }

            return await query.OrderByDescending(r => r.RequestDate).ToListAsync();
        }

        public async Task<bool> AddRepairRequestAsync(RepairRequest request)
        {
            try
            {
                using var context = new AppDbContext();
                context.RepairRequests.Add(request);
                await context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateRepairRequestAsync(RepairRequest request)
        {
            try
            {
                using var context = new AppDbContext();
                context.Entry(request).State = EntityState.Modified;
                await context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}