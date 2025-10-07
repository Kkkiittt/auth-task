using Auth.Data;

namespace Auth.Api.Dtos;

public class UserGetDto
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Surname { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public string Phone { get; set; } = string.Empty;

	public UserGetDto(User user)
	{
		Id = user.Id;
		Name = user.Name;
		Surname = user.Surname;
		Email = user.Email;
		Username = user.Username;
		Phone = user.Phone;
	}
}
