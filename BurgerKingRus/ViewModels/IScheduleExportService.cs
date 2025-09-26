using BurgerKingRus.Models;
using System;
using System.Collections.Generic;

namespace BurgerKingRus.Services
{
    public interface IScheduleExportService
    {
        void ExportSchedules(List<Schedule> schedules, DateTime startDate, DateTime endDate);
    }
}