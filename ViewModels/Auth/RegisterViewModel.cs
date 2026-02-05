using System.ComponentModel.DataAnnotations;

namespace StudentPortalSystem.ViewModels.Auth;

public class RegisterViewModel
{
    [Required]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = null!;
}