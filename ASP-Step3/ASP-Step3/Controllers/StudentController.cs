using Microsoft.AspNetCore.Mvc;



namespace ASP_Step3.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentController : ControllerBase
    {


        // getting maltiple students  name based on id
        List<Student> s1 = new List<Student>()
         {
             new Student{id=1,name="janu"},
             new Student{id=2,name="bhargavi"}

         };
        [HttpGet]
        [Route("getStudents")]
        public IActionResult GetStudents()
        {
            return Ok("student api working");
        }
        [HttpGet("{id}")]

        public IActionResult GetStudents(int id)
        {
            var student = s1.FirstOrDefault(x => x.id == id);
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }
    }


    internal class Student
    {

        public int id { get; set; }
        public string name { get; set; } = string.Empty;
    }
}
