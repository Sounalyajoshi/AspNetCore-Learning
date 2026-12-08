using System;

using Microsoft.AspNetCore.Mvc;


using ASP_Step_5.Models;

namespace ASP_Step_5.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
         static Employee emp = new Employee
        {
            Id = 101,
            Name = "janu",
            email = "janu@123",
            password = "12345@ja",
            age = 12,
            salary = 20000,
            phonenum = 1234567889l
        };

        [HttpGet]
        [Route("getEmployeedetail")]

        public IActionResult getEmployeedetail()
        {


            return Ok(emp);
        }

        [HttpGet]
        [Route("employeeDto")]

        public IActionResult employeeDto()
        {

            EmployeeDto empdto = new EmployeeDto
            {

                Id = emp.Id,
                Name = emp.Name,
                age = emp.age,
                email = emp.email,

            };

            return Ok(empdto);
        }



    }

    class EmployeeDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string email { get; set; }

        public int age { get; set; }

    }
}
