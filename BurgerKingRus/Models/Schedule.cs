using System;
using System.ComponentModel;

namespace BurgerKingRus.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        // Навигационное свойство
        public virtual Employee Employee { get; set; }

        public DateTime WorkDate { get; set; } = DateTime.Now;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string ShiftType { get; set; } = "Day";
    }
}