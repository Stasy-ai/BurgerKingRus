using System.ComponentModel;

namespace BurgerKingRus.Models
{
    public class Product
    {
        public int Id { get; set; }

        [DisplayName("Название")]
        public string Name { get; set; } = "";

        [DisplayName("Категория")]
        public string Category { get; set; } = "";

        [DisplayName("Цена")]
        public decimal Price { get; set; }

        [DisplayName("Описание")]
        public string Description { get; set; } = "";

        [DisplayName("Активен")]
        public bool IsActive { get; set; } = true;
    }
}