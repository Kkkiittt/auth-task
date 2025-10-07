using System.ComponentModel.DataAnnotations;

using Auth.Data;

using static BCrypt.Net.BCrypt;
namespace Auth.Api.Dtos;

public class UserCreateDto
{
	[EmailAddress]
	public string Email { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;

	public User ToUser()
	{
		return new User
		{
			Email = Email,
			Username = Username,
			Password = HashPassword(Password)
		};
	}
}
