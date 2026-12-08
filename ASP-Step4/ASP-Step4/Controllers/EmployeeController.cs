using Microsoft.AspNetCore.Mvc;
using ASP_Step4.Models;
using System.Linq;
using System.Collections.Generic;



namespace ASP_Step4.Controllers
{
    [ApiController]
    [Route("/api/[Controller]")]
    public class EmployeeController:ControllerBase
    {

        [HttpGet]
        [Route("GetEmployee/{name}")]
        public IActionResult GetEmployee(string name)
        {
            List<Employee> emp = new List<Employee>()
            {
                 new Employee{Id=101,Name="smith",Department="IT",Salary=20000},
                 new Employee{Id=102,Name="Allen",Department="HR",Salary=25000},
                 new Employee{Id=103,Name="John",Department="IT",Salary=30000},
            };
            var result = emp.Where(e=>e.Name == name).ToList();

            return Ok(result);
        }



    }
    
}
