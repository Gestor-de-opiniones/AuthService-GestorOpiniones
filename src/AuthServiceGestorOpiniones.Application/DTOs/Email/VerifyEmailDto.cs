using System.ComponentModel.DataAnnotations;

namespace AuthServiceGestorOpiniones.Application.DTOs.Email;

public class VerifyEmailDto
{
    [Required]
    public string Token { get; set; } = string.Empty;
}