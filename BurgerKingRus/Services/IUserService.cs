using BurgerKingRus.Data;
using BurgerKingRus.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BurgerKingRus.Services
{
    public interface IUserService
    {
        Task<User> GetCurrentUserAsync();
        Task<bool> UpdateUserAsync(User user);
    }

    public class UserService : IUserService
    {
        public async Task<User> GetCurrentUserAsync()
        {
            using var context = new AppDbContext();

            // TODO: Заменить на реальный ID текущего пользователя
            // Пока берем первого пользователя из базы для примера
            return await context.Users.FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                using var context = new AppDbContext();
                context.Users.Update(user);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}