using BurgerKingRus.Models;

public class StopList
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
    public string Reason { get; set; } = "";
    public string ServiceType { get; set; } = "All";
    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime? EndDate { get; set; }

    // Правильные названия столбцов из базы данных
    public string CreatedBy { get; set; } = "System"; // или текущий пользователь
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}