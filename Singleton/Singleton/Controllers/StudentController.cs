using Microsoft.AspNetCore.Mvc;
using Singleton.Interfaces;
using Singleton.Services;

namespace Singleton.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentController:ControllerBase
    {
        private IStudent _student1;
        private IStudent _student2;

        public StudentController(IStudent student1,IStudent student2)
        {
            _student1 = student1;
            _student2 = student2;
        }

        [HttpGet("getStudent")]
        public IActionResult getStudent()
        {
            return Ok(new
            {
                s1 = _student1.getId(),
                s2 = _student2.getId()
            });
        }

    }
}
