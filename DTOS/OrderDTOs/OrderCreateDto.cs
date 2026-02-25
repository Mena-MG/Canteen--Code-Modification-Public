using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.OrderDTOs
{
    public class OrderCreateDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public List<OrderItemCreateDto> Items { get; set; }

        public decimal TotalAmount { get; set; }
    }


}
