using System.ComponentModel.DataAnnotations;

namespace Compras.Dto
{
    public class RegisterUserRequestDto
    {
        [Required]
        [StringLength(200)]
        public string FirstName { get; set; } = default!;

        [Required]
        [StringLength(200)]
        public string LastName { get; set; } = default!;

        [EmailAddress]
        public string Email { get; set; } = default!;

        [StringLength(20)]
        [Required]
        public string DocumentNumber { get; set; } = default!;

        public int DocumentType { get; set; }

        public int Age { get; set; }

        [Required]
        public string Password { get; set; } = default!;

        [Compare(nameof(Password), ErrorMessage = "Las contraseñas deben coincidir.")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
