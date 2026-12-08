
using Microsoft.AspNetCore.Mvc;
using ASP_Step6.Services;
using ASP_Step6.Models;

    namespace ASP_Step6.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController:ControllerBase
    {

        [HttpGet]
        [Route("getEmployee/")]
        public async Task<IActionResult> getStudent()
        {
            EmployeeService emp = new EmployeeService();
          
           var data= emp.getEmployee();

            return Ok(data);


        }


}
}
