using BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UbicacionController : ControllerBase
    {
        private readonly IEstado _estado;
        private readonly IMunicipio _municipio;
        private readonly IColonia _colonia;

        public UbicacionController(IEstado estado, IMunicipio municipio, IColonia colonia)
        {
            _estado = estado;
            _municipio = municipio;
            _colonia = colonia;
        }

        [HttpGet]
        [Route("EstadoGetAll")]
        public IActionResult EstadoGetAll()
        {
            var result = _estado.EstadoGetAll();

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
        [Route("MunicipioGetAll/{IdEstado}")]
        public IActionResult MunicipioGetAll(int IdEstado)
        {
            var result = _municipio.MunicipioGetAll(IdEstado);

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
        [Route("ColoniaGetAll/{IdMunicipio}")]
        public IActionResult ColoniaGetAll(int IdMunicipio)
        {
            var result = _colonia.ColoniaGetAll(IdMunicipio);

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
