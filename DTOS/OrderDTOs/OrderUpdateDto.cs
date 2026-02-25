using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.OrderDTOs
{
    public class OrderUpdateDto
    {
        [Required]
        public List<OrderItemCreateDto> Items { get; set; }
    }


}
