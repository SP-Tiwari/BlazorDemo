using System.ComponentModel.DataAnnotations;
namespace Week7.Blazor.Client.Auth;

public sealed class LoginRequest
{
	[Required, EmailAddress]
	public string Email { get; set; } = "";
	[Required]
	public string Password { get; set; } = "";
}