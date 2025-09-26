using BurgerKingRus.Data;
using BurgerKingRus.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly AppDbContext _context;

        public ScheduleService()
        {
            _context = new AppDbContext();
        }

        public async Task AddScheduleAsync(Schedule schedule)
        {
            try
            {
                // Убедимся, что Employee не привязан к контексту (чтобы избежать конфликтов)
                schedule.Employee = null;

                _context.Schedules.Add(schedule);
                await _context.SaveChangesAsync();

                // После сохранения загружаем полные данные сотрудника
                await _context.Entry(schedule)
                    .Reference(s => s.Employee)
                    .LoadAsync();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Ошибка базы данных при добавлении смены: {dbEx.Message}", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении смены: {ex.Message}", ex);
            }
        }

        // Остальные методы остаются без изменений
        public async Task<List<Schedule>> GetSchedulesAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Schedules
                .Include(s => s.Employee) // Явно включаем загрузку сотрудника
                .Where(s => s.WorkDate >= startDate && s.WorkDate <= endDate)
                .OrderBy(s => s.WorkDate)
                .ThenBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<List<Schedule>> SearchSchedulesAsync(string searchText, DateTime startDate, DateTime endDate)
        {
            var searchTextLower = searchText.ToLower();
            return await _context.Schedules
                .Include(s => s.Employee) // Явно включаем загрузку сотрудника
                .Where(s => s.WorkDate >= startDate && s.WorkDate <= endDate &&
                           (s.Employee.FullName.ToLower().Contains(searchTextLower) ||
                            s.ShiftType.ToLower().Contains(searchTextLower) ||
                            s.WorkDate.ToString("dd.MM.yyyy").Contains(searchText) ||
                            s.EmployeeId.ToString().Contains(searchText)))
                .ToListAsync();
        }

        public async Task UpdateScheduleAsync(Schedule schedule)
        {
            var existingSchedule = await _context.Schedules.FindAsync(schedule.Id);
            if (existingSchedule != null)
            {
                existingSchedule.EmployeeId = schedule.EmployeeId;
                existingSchedule.WorkDate = schedule.WorkDate;
                existingSchedule.StartTime = schedule.StartTime;
                existingSchedule.EndTime = schedule.EndTime;
                existingSchedule.ShiftType = schedule.ShiftType;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteScheduleAsync(int scheduleId)
        {
            var schedule = await _context.Schedules.FindAsync(scheduleId);
            if (schedule != null)
            {
                _context.Schedules.Remove(schedule);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> HasScheduleConflictAsync(int employeeId, DateTime workDate, int? excludeScheduleId = null)
        {
            var query = _context.Schedules
                .Where(s => s.EmployeeId == employeeId &&
                           s.WorkDate.Date == workDate.Date);

            if (excludeScheduleId.HasValue)
            {
                query = query.Where(s => s.Id != excludeScheduleId.Value);
            }

            return await query.AnyAsync();
        }
    }
}