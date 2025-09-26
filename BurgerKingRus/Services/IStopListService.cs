using BurgerKingRus.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public interface IStopListService
    {
        Task<List<StopList>> GetStopListAsync();
        Task<List<Product>> GetAvailableProductsAsync();
        Task<bool> AddToStopListAsync(StopList stopItem);
        Task<bool> RemoveFromStopListAsync(int stopItemId);
    }
}