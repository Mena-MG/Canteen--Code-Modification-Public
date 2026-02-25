using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.WalletDTOs
{
    public class WalletTopUpDto
    {
        [Range(1, double.MaxValue)]
        public decimal Amount { get; set; }
    }
}
