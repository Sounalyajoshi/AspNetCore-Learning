
using Microsoft.AspNetCore.Mvc;
using ASP_Step6.Services;
using ASP_Step6.Models;
namespace ASP_Step6.Controllers
    
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentController:ControllerBase
    {
        [HttpGet]
        [Route("getStudent")]
     public async Task<IActionResult> getStudent()
        {
            StudentServices studentservice = new StudentServices();
            //var data = studentservice.getStudent();

            List<Student> data = studentservice.getStudent().ToList();
            return Ok(data);

        }


    }
}
