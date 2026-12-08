using Microsoft.AspNetCore.Mvc;


namespace ASP_Step3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {

        [HttpGet]
        [Route("getEmployee")]
        public string getEmployee()
        {
            return "employee details";

        }
        [HttpGet]
        [Route("work")]
        public IActionResult work()
        {
            return Ok("work done");
        }
        [HttpGet]
        [Route("getemployes")]
        public List<string> getEmployes()
        {
            return new List<string>
            {
                "rahul",
                "ramya"
            };

        }

        [HttpGet]
        [Route("GetEmployee/{id}")]
        public string GetEmployee(int id)
        {
            return "employee is:" + id;
        }





        private class Employee
        {
            public int id { get; set; }
            public string name { get; set; } = string.Empty;
        }



    }
}

