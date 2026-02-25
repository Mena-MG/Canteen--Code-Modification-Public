using System.ComponentModel.DataAnnotations;

namespace canteenSYS.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        public string Role { get; set; }

        public string ?Class { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public Wallet Wallet { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
