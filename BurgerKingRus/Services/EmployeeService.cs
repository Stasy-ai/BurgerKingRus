using BurgerKingRus.Data;
using BurgerKingRus.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public class EmployeeService : IEmployeeService
    {
        public async Task<List<Employee>> GetEmployeesAsync()
        {
            using var context = new AppDbContext();
            return await context.Employees.OrderBy(e => e.FullName).ToListAsync();
        }

        public async Task<List<Employee>> GetEmployeesAsync(string searchText, string positionFilter, bool? activeOnly)
        {
            using var context = new AppDbContext();
            var query = context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(e => e.FullName.Contains(searchText) ||
                                       e.Email.Contains(searchText) ||
                                       e.Phone.Contains(searchText));
            }

            if (!string.IsNullOrEmpty(positionFilter) && positionFilter != "Все")
            {
                query = query.Where(e => e.Position == positionFilter);
            }

            if (activeOnly == true)
            {
                query = query.Where(e => e.IsActive);
            }

            return await query.OrderBy(e => e.FullName).ToListAsync();
        }

        public async Task<bool> AddEmployeeAsync(Employee employee)
        {
            try
            {
                using var context = new AppDbContext();
                context.Employees.Add(employee);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                using var context = new AppDbContext();
                context.Entry(employee).State = EntityState.Modified;
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                using var context = new AppDbContext();
                var employee = await context.Employees.FindAsync(id);
                if (employee != null)
                {
                    context.Employees.Remove(employee);
                    await context.SaveChangesAsync();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}