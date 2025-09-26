using BurgerKingRus.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace BurgerKingRus
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Создаем и настраиваем базу данных
            InitializeDatabase();

            base.OnStartup(e);
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    // Простое создание базы данных если не существует
                    context.Database.EnsureCreated();

                    // Проверяем есть ли пользователи, если нет - добавляем тестового
                    if (!context.Users.Any())
                    {
                        context.Users.Add(new Models.User
                        {
                            Username = "admin",
                            Password = "admin123",
                            FullName = "Администратор",
                            Role = "Admin",
                            Email = "admin@burgerking.ru"
                        });
                        context.SaveChanges();
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}