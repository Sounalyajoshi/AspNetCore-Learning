namespace MiddleWareExtensionPractice.Middleware
{
    public class StudentMiddleware
    {

        private readonly RequestDelegate _next;
        public StudentMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("student middleware started");
            await _next(context);
    
            Console.WriteLine("student middleware completed");


        }
    }
}
