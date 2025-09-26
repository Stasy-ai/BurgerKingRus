using BurgerKingRus.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace BurgerKingRus.Services
{
    public class ScheduleExportService : IScheduleExportService
    {
        public void ExportSchedules(List<Schedule> schedules, DateTime startDate, DateTime endDate)
        {
            try
            {
                // Реализация экспорта расписания в Excel
                // Можно использовать EPPlus, ClosedXML или просто CSV

                string fileName = $"Расписание_{startDate:ddMMyyyy}_{endDate:ddMMyyyy}.xlsx";

                // Здесь будет логика создания Excel файла
                // Пока просто покажем сообщение
                MessageBox.Show($"Экспорт расписания в файл: {fileName}\n" +
                               $"Количество смен: {schedules.Count}\n" +
                               $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}",
                               "Экспорт расписания",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}