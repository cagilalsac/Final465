using Users.APP.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Users.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DbController : ControllerBase
    {
        [HttpGet("[action]")]
        public IActionResult Seed()
        {
            var usersDbFactory = new UsersDbFactory();
            usersDbFactory.Seed();
            return Ok("Database seed successful.");
        }
    }
}
