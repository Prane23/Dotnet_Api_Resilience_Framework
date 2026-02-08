using System.ComponentModel.DataAnnotations;

namespace Error_Handling.Models
{
    public class UserRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

}
