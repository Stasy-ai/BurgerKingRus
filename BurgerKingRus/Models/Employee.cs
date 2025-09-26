using System.ComponentModel;

namespace BurgerKingRus.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [DisplayName("ФИО")]
        public string FullName { get; set; } = "";

        [DisplayName("Должность")]
        public string Position { get; set; } = "";

        [DisplayName("Телефон")]
        public string Phone { get; set; } = "";

        [DisplayName("Email")]
        public string Email { get; set; } = "";

        [DisplayName("Дата приема")]
        public DateTime HireDate { get; set; } = DateTime.Now;

        [DisplayName("Зарплата")]
        public decimal Salary { get; set; }

        [DisplayName("Активен")]
        public bool IsActive { get; set; } = true;

        public Employee Clone()
        {
            return new Employee
            {
                Id = this.Id,
                FullName = this.FullName,
                Position = this.Position,
                Phone = this.Phone,
                Email = this.Email,
                HireDate = this.HireDate,
                Salary = this.Salary,
                IsActive = this.IsActive
            };
        }
    }
}