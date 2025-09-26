using BurgerKingRus.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace BurgerKingRus.Services
{
    public class ExcelExportService : IExcelExportService
    {
        public async Task<bool> ExportToExcel<T>(IEnumerable<T> data, string fileName, string sheetName = "Data")
        {
            return await Task.Run(() =>
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add(sheetName);

                        // Получаем свойства с атрибутами DisplayName
                        var properties = typeof(T).GetProperties()
                            .Where(p => p.GetCustomAttribute<DisplayNameAttribute>() != null)
                            .ToArray();

                        // Заголовки
                        for (int i = 0; i < properties.Length; i++)
                        {
                            var displayName = properties[i].GetCustomAttribute<DisplayNameAttribute>()?.DisplayName
                                            ?? properties[i].Name;
                            worksheet.Cell(1, i + 1).Value = displayName;
                            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                        }

                        // Данные
                        int row = 2;
                        foreach (var item in data)
                        {
                            for (int col = 0; col < properties.Length; col++)
                            {
                                var value = properties[col].GetValue(item);
                                worksheet.Cell(row, col + 1).Value = value?.ToString() ?? "";
                            }
                            row++;
                        }

                        // Авто-размер колонок
                        worksheet.Columns().AdjustToContents();

                        // Сохраняем файл
                        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        string filePath = Path.Combine(desktopPath, fileName);

                        workbook.SaveAs(filePath);
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            });
        }

        public async Task<string> GenerateCsv<T>(IEnumerable<T> data)
        {
            return await Task.Run(() =>
            {
                var properties = typeof(T).GetProperties()
                    .Where(p => p.GetCustomAttribute<DisplayNameAttribute>() != null)
                    .ToArray();

                var lines = new List<string>();

                // Заголовки
                var header = string.Join(";", properties.Select(p =>
                    p.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? p.Name));
                lines.Add(header);

                // Данные
                foreach (var item in data)
                {
                    var line = string.Join(";", properties.Select(p =>
                    {
                        var value = p.GetValue(item);
                        return value?.ToString()?.Replace(";", ",") ?? "";
                    }));
                    lines.Add(line);
                }

                return string.Join(Environment.NewLine, lines);
            });
        }
    }
}