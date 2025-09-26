using System.Collections.Generic;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public interface IExcelExportService
    {
        Task<bool> ExportToExcel<T>(IEnumerable<T> data, string fileName, string sheetName = "Data");
        Task<string> GenerateCsv<T>(IEnumerable<T> data);
    }
}