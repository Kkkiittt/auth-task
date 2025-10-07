namespace Auth.Api.Exceptions;

public class NotFoundException : MyException
{
	public string Resource { get; set; }

	public NotFoundException(string resource) : base($"{resource} is not found")
	{
		Resource = resource;
	}
}
