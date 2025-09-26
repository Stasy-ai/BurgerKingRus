using BurgerKingRus.Data;
using BurgerKingRus.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace BurgerKingRus.Services
{
    public class StopListService : IStopListService
    {
        public async Task<List<StopList>> GetStopListAsync()
        {
            using var context = new AppDbContext();
            return await context.StopLists
                .Include(sl => sl.Product) // Важно: включаем связанные данные о продукте
                .Where(sl => sl.EndDate == null || sl.EndDate > DateTime.Now)
                .OrderByDescending(sl => sl.StartDate)
                .ToListAsync();
        }


        public async Task<List<Product>> GetAvailableProductsAsync()
        {
            using var context = new AppDbContext();

            // Получаем ID продуктов, которые сейчас в стоп-листе
            var stoppedProductIds = await context.StopLists
                .Where(sl => sl.EndDate == null || sl.EndDate > DateTime.Now)
                .Select(sl => sl.ProductId)
                .ToListAsync();

            // Возвращаем продукты, которых нет в стоп-листе
            return await context.Products
                .Where(p => !stoppedProductIds.Contains(p.Id) && p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<bool> AddToStopListAsync(StopList stopItem)
        {
            try
            {
                using var context = new AppDbContext();

                var newStopItem = new StopList
                {
                    ProductId = stopItem.ProductId,
                    Reason = stopItem.Reason,
                    ServiceType = stopItem.ServiceType,
                    StartDate = DateTime.Now,
                    EndDate = null,
                    CreatedBy = "Admin", // Укажите логин текущего пользователя или систему
                    CreatedDate = DateTime.Now
                };

                context.StopLists.Add(newStopItem);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка");
                return false;
            }
        }

        public async Task<bool> RemoveFromStopListAsync(int stopItemId)
        {
            try
            {
                using var context = new AppDbContext();
                var stopItem = await context.StopLists.FindAsync(stopItemId);
                if (stopItem != null)
                {
                    stopItem.EndDate = DateTime.Now;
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