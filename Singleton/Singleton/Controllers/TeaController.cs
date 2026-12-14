using Microsoft.AspNetCore.Mvc;
using Singleton.Interfaces;


namespace Singleton.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TeaController:ControllerBase
    {
        private ITea _Customer1;
        private ITea _Customer2;

        public TeaController(ITea Customer1,ITea Customer2)
        {
            _Customer1 = Customer1;
            _Customer2 = Customer2;

        }

        [HttpGet("orderTea")]
       public IActionResult orderTea()
        {
            var cup1 = _Customer2.getTea();
            var cup2 = _Customer2.getTea();


            return Ok(new
            {
                Customer1 = cup1,
                Customer2 = cup2
            });
        }


    }
}
