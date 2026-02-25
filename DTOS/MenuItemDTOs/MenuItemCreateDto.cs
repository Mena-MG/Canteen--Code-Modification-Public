using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.MenuItemDTOs
{
    public class MenuItemCreateDto
    {
        [Required]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }
    }

}
