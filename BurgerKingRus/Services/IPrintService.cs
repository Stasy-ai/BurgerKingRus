using BurgerKingRus.Models;
using System;
using System.Collections.Generic;

namespace BurgerKingRus.Services
{
    public interface IPrintService
    {
        void PrintSchedule(List<Schedule> schedules, DateTime startDate, DateTime endDate);
    }
}