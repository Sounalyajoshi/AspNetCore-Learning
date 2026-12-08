using Microsoft.AspNetCore.Mvc;
using ASP_Step4.Models;
using System.Linq;
using System.Collections.Generic;

namespace ASP_Step4.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentController:ControllerBase
    {
        [HttpGet]
        [Route("GetStudents/{id}")]

        public IActionResult GetStudents(int id)
        {
            List<Student> students = new List<Student>
            {
                new Student{Id=1,Name="smith",Course="csharp",Age=21},
                new Student{Id=2,Name="john",Course="JS",Age=23},
            };

            var Result = students.Where(s => s.Id == id).ToList();
            return Ok(Result);
        }

        [HttpGet("GetStudentByIdQuery")]
        
        public IActionResult GetEmployeeByIdQuery([FromQuery] int id)
        {
            return Ok("student is:" + id);
        }

        }

    }

