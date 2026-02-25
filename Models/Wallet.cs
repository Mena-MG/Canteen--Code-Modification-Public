namespace canteenSYS.Models
{
    public class Wallet
    {
        public int Id { get; set; }

        public decimal Balance { get; set; }

        public bool IsActive { get; set; }

        public DateTime? LastTopUp { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
