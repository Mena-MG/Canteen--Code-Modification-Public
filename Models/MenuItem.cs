using System.ComponentModel.DataAnnotations;

namespace canteenSYS.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }

        public ICollection<OrderMenuItem> OrderMenuItems { get; set; }
    }
}
