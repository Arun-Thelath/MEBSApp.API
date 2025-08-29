using MEBSApp.Domain.Entities;
using MEBSApp.Infrastructure.JWTService;
using Microsoft.AspNetCore.Mvc;

namespace MEBSApp.API.Controllers.AuthController
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
       
        private readonly JwtService _jwtService;

        public AuthController(IConfiguration configuration, JwtService jwtService)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _jwtService = jwtService ?? throw new ArgumentNullException(nameof(jwtService));
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginModel loginModel)
        {
            if (loginModel.Username != "admin" || loginModel.Password != "password")
            {
                return Unauthorized("Invalid Credentials");
            }
            var token = _jwtService.GenerateToken(loginModel.Username, loginModel.Password);
            return Ok(new { Token = token });
        }
    }
}




