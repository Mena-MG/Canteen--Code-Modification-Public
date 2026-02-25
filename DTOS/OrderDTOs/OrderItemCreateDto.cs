using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.OrderDTOs
{
    public class OrderItemCreateDto
    {
        [Required]
        public int MenuItemId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }


}
