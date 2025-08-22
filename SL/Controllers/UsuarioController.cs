using BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SL.Controllers
{
    [Route("api/[controller]")]
    
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuario _usuario;

        public UsuarioController(IUsuario usuario)
        {
            _usuario = usuario;
        }

        [HttpGet]
        [Authorize]
        [Route("UsuarioGetAll")]
        public IActionResult UsuarioGetAll()
        {
            var result = _usuario.UsuarioGetAll();

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        [HttpGet]
        [Authorize]
        [Route("UsuarioGetById/{IdUsuario}")]
        public IActionResult UsuarioGetById(int IdUsuario)
        {
            var result = _usuario.UsuarioGetById(IdUsuario);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        [HttpPost]
        [Route("UsuarioAdd")]
        public IActionResult UsuarioAdd([FromBody] ML.Usuario usuario)
        {
            var result = _usuario.UsuarioAdd(usuario);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        [HttpPut]
        [Authorize]
        [Route("UsuarioUpdate")]
        public IActionResult UsuarioUpdate([FromBody] ML.Usuario usuario)
        {
            var result = _usuario.UsuarioUpdate(usuario);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }
    }
}
