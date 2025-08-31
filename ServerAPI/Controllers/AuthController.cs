using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerAPI.Services;
using ServerAPI.View;

namespace ServerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        UserAuthService userAuthService { get; set; }
        public AuthController(UserAuthService userAuthService) {
            this.userAuthService = userAuthService;
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] View.LoginData loginData)
        {

            if (loginData.Name == "test" && loginData.Password == "test")
            {
                var user = new User("admin");
                var token = userAuthService.Generate(user);
                return Ok(new { token });
            }
            return BadRequest();

        }
    }
}
