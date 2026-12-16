using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;

namespace ASP_Step9_HttpContext_Client.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        [HttpGet]
        [Route("showContext/{id}")]
        public IActionResult showContext()
        {
            var id = HttpContext.Request.RouteValues["id"];

            var age = HttpContext.Request.Query["age"];
            var location = HttpContext.Request.Query["location"];
            return Ok(new
            {
                EmployeeId = id,
                EmployeeAge = age,
                EmployeeLocation = location
            });

        }
        [HttpGet]
        [Route("getDetails/{id}")]
       public IActionResult getDetails()
        {
            HttpContext context = HttpContext;
            var Empid=context.Request.RouteValues["id"];
            var Empsalary = context.Request.Query["salary"];

            var EmpDepartment = context.Request.Query["department"];

            return Ok(new
            {
                ID = Empid,
                Salary=Empsalary,
                Department=EmpDepartment
            });
        }

    }
}
