using System.ComponentModel.DataAnnotations;

namespace AbronalPlatform11.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "ኢሜይል ማስገባት ግዴታ ነው")]
        [EmailAddress(ErrorMessage = "እባክዎ ትክክለኛ ኢሜይል ያስገቡ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "የይለፍ ቃል ማስገባት ግዴታ ነው")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "አስታውሰኝ")]
        public bool RememberMe { get; set; }
    }
}