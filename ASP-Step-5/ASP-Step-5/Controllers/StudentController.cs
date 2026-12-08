using System;
using ASP_Step_5.Models;
using Microsoft.AspNetCore.Mvc;
using ASP_Step_5.DTOs;


namespace ASP_Step_5.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentController:ControllerBase
    {
        static StudentDetails student = new StudentDetails
        {
            id = 101,
            name = "smith",
            marks = 87.56,
            age=24,
            isPass=true,
            favsubject="ASPNETCORE",
           email="smith@123",
            course="AspnetCore"
        };
        // this api accepts the get request in this u get all student  records
        [HttpGet]
        [Route("getStudent")]
        public IActionResult getStudent()
        {
            return Ok(student);
        }

        [HttpGet]    // this api accepts the only select records
        [Route("getstudentDto")]
        public IActionResult getstudentDto()
        {
            StudentDto dto = new StudentDto
            {
                id = student.id,
                name=student.name,
                email=student.email,
                course=student.course
            };

            return Ok(dto);
        }















        }
    }
