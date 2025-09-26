using BurgerKingRus.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public interface IRepairService
    {
        Task<List<RepairRequest>> GetRepairRequestsAsync();
        Task<List<RepairRequest>> GetRepairRequestsAsync(string statusFilter);
        Task<bool> AddRepairRequestAsync(RepairRequest request);
        Task<bool> UpdateRepairRequestAsync(RepairRequest request);
    }
}