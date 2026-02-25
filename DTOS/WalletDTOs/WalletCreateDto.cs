using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.WalletDTOs
{
    public class WalletCreateDto
    {
        [Required]
        public int CustomerId { get; set; }
    }
}
