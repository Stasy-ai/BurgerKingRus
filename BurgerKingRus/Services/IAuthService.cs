using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BurgerKingRus.Models;

namespace BurgerKingRus.Services
{
    public interface IAuthService
    {
        bool Login(string username, string password);
        User? GetCurrentUser();
    }
}