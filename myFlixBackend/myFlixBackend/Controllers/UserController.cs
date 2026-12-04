using Microsoft.AspNetCore.Mvc;
using myFlixBackend.Models;

namespace myFlixBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
      
        [HttpGet]
        public IActionResult Get()
        {
            var response = new User
            {
                Email = "teste@email.com",
                Name = "Teste"
            };

            return Ok(response);
        }

        [HttpGet("all", Name = "GetAllUsers")]
        public IEnumerable<User> GetAllUsers()
        {
            return [];
        }
    }
}
