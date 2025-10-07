using Auth.Data;

namespace Auth.Api.Dtos;

public class UserUpdateDto
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Surname { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public string Phone { get; set; } = string.Empty;

	public void SetUser(User user)
	{
		user.Email = Email;
		user.Name = Name;
		user.Surname = Surname;
		user.Username = Username;
		user.Phone = Phone;
	}
}
