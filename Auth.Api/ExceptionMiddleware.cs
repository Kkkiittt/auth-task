
using Auth.Api.Exceptions;

namespace Auth.Api;

public class ExceptionMiddleware : IMiddleware
{
	public Task InvokeAsync(HttpContext context, RequestDelegate next)
	{
		try
		{
			Console.WriteLine(context.Request.Headers.FirstOrDefault(x=>x.Key=="Authorization").Value);
			return next(context);
		}
		catch(NotFoundException ex)
		{
			context.Response.StatusCode = 404;
			return context.Response.WriteAsJsonAsync(new { error = ex.Message });
		}
		catch(TakenException ex)
		{
			context.Response.StatusCode = 409;
			return context.Response.WriteAsJsonAsync(new { error = ex.Message });
		}
		catch(MyException ex)
		{
			context.Response.StatusCode = 400;
			return context.Response.WriteAsJsonAsync(new { error = ex.Message });
		}
		catch(Exception ex)
		{
			context.Response.StatusCode = 500;
			return context.Response.WriteAsJsonAsync(new { error = ex.Message });
		}
	}
}
