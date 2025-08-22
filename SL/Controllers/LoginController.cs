using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace SL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly IAuth _auth;
        private readonly IUsuario _usuario;

        public LoginController(IAuth auth, IUsuario usuario)
        {
            _auth = auth;
            _usuario = usuario;
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login([FromBody] ML.Auth auth)
        {
            var result = _auth.Login(auth.Correo, auth.Contraseña);

            if (result.Correct)
            {
                ML.Usuario usuario = new ML.Usuario();
                usuario = (ML.Usuario)result.Object;
                
                var token = GenerateJwtToken(usuario.Nombre);
                usuario.Auth.token = token;
                result.Object = usuario;
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        private string GenerateJwtToken(string username)
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Esta_es_la_contraseña_secreta_127"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "yourdomain.com",
                audience: "yourdomain.com",
                claims: claims,
                expires: DateTime.Now.AddMinutes(10),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
