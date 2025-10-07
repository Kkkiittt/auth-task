namespace Auth.Api.Exceptions;

public class TakenException : MyException
{
	public string Resource { get; set; }
	public TakenException(string resource) : base($"{resource} is already taken")
	{
		Resource = resource;
	}
}
