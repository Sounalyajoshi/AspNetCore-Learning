using Microsoft.AspNetCore.Mvc;
using Middleware_Concept.Interface;

namespace Middleware_Concept.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UserController:ControllerBase
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("getUser")]
        public  IActionResult getUsers()
        {
            List<User> users = _userService.getUser();
            return Ok(users);
        }
    }
}
