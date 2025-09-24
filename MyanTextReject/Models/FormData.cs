using System.ComponentModel.DataAnnotations;

namespace MyanTextReject.Models
{
    public class FormData
    {
        [Required(ErrorMessage = "Name is required.")]
        // This regex allows English letters, numbers, spaces, and common symbols.
        // It's the same rule as the one used in JavaScript for consistency.
        [RegularExpression("^[a-zA-Z0-9\\s.,!@#$%^&*()_+\\-=\\[\\]{};':\"\\\\|,<.>\\/?`~]*$",
        ErrorMessage = "Please use only English letters, numbers, and symbols.")]
        public string Name { get; set; }
    }
}
