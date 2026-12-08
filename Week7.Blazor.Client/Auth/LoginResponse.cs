using System.Text.Json.Serialization;
namespace Week7.Blazor.Client.Auth;

public sealed class LoginResponse
{
	[JsonPropertyName("accessToken")]
	public string AccessToken { get; set; } = "";
	[JsonPropertyName("tokenType")]
	public string TokenType { get; set; } = "Bearer";
}