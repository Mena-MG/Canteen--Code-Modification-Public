using System.ComponentModel.DataAnnotations;

namespace canteenSYS.DTOS.CustomerDTOS
{
    public class    CustomerCreateDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Role { get; set; }

        public string Class { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
