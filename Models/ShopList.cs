using SQLite;

namespace PopMadalinaCristinaLab7.Models
{
    public class ShopList
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(250), Unique]
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Budget { get; set; }
    }
}
