namespace Auth.Api.Dtos;

public class PasswordChangeDto
{
	public string OldPassword { get; set; }
	public string NewPassword { get; set; }

	public PasswordChangeDto()
	{
		OldPassword = string.Empty;
		NewPassword = string.Empty;
	}
}
