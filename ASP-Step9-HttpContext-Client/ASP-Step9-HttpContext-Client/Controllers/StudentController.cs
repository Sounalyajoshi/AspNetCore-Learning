using Microsoft.AspNetCore.Mvc;

namespace ASP_Step9_HttpContext_Client.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentController:ControllerBase
    {

        [HttpGet("getStudent")]

        public IActionResult getStudent()
        {
            HttpContext context = HttpContext;

            var studentName = context.Request.Headers["StudentName"];
            var department = context.Request.Headers["Department"];
            var city = context.Request.Headers["City"];
            return Ok(new
            {
                name = studentName,
                Department=department,
                City=city
            });

        }

    }
}
