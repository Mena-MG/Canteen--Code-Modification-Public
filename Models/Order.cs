using System.ComponentModel.DataAnnotations;

namespace canteenSYS.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        public string Status { get; set; }

        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<OrderMenuItem> OrderMenuItems { get; set; }
    }
}
