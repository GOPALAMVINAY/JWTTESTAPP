using JWTTESTAPP.Dto;
using JWTTESTAPP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JWTTESTAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenerateTokenController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AptonlineContext _context;
        public GenerateTokenController(IConfiguration config, AptonlineContext Context)
        {
            _config = config;
            _context = Context;
        }

        [HttpPost]
        [Route("GenerateToken")]
        public async Task<ActionResult> GenerateToken(LoginDto logindto)
        {
            if (logindto == null || logindto.username == null || logindto.password == null)
            {
                logindto.errmsg ="Invalid credentials";
                return BadRequest(logindto);
            }
            //check authenticated with supplied credentials
            
            Usermaster  user = await _context.Usermasters.FirstOrDefaultAsync(u => u.Username == logindto.username && u.Password == logindto.password);
            if (user == null)
            {
                logindto.errmsg = "Invalid credentials";
                return BadRequest(logindto);
            }
            // now that user is authenticated, generate claims,role
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role)
            };
            //create key
            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            //create signing credentials based on key and algorithm
            var signIn = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);
            //create token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,

                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: signIn
                );

           string generatetoken = new JwtSecurityTokenHandler().WriteToken(token);
            logindto.jwttoken = generatetoken;

            return Ok(logindto);
        }

    }
}
