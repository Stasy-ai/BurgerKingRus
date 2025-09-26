using BurgerKingRus.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public interface IScheduleService
    {
        Task<List<Schedule>> GetSchedulesAsync(DateTime startDate, DateTime endDate);
        Task<List<Schedule>> SearchSchedulesAsync(string searchText, DateTime startDate, DateTime endDate);
        Task AddScheduleAsync(Schedule schedule);
        Task UpdateScheduleAsync(Schedule schedule);
        Task DeleteScheduleAsync(int scheduleId);
        Task<bool> HasScheduleConflictAsync(int employeeId, DateTime workDate, int? excludeScheduleId = null);
    }
}