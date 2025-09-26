using BurgerKingRus.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace BurgerKingRus.Services
{
    public class PrintService : IPrintService
    {
        public void PrintSchedule(List<Schedule> schedules, DateTime startDate, DateTime endDate)
        {
            try
            {
                // Простая реализация печати
                MessageBox.Show($"Печать {schedules.Count} смен\nПериод: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}",
                    "Печать", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}