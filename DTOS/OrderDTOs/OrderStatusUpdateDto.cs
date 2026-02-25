using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.OrderDTOs
{
    public class OrderStatusUpdateDto
    {
        [Required]
        public string Status { get; set; }
    }


}
