using BurgerKingRus.Data;
using BurgerKingRus.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BurgerKingRus.Services
{
    public class AuthService : IAuthService
    {
        private User? _currentUser;

        public bool Login(string username, string password)
        {
            using var context = new AppDbContext();
            _currentUser = context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            return _currentUser != null;
        }

        public User? GetCurrentUser() => _currentUser;
    }
}