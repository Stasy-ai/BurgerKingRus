using BurgerKingRus.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetEmployeesAsync();
        Task<List<Employee>> GetEmployeesAsync(string searchText, string positionFilter, bool? activeOnly);
        Task<bool> AddEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}