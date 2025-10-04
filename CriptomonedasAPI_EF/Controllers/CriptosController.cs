using CriptomonedasAPI_EF.Models;
using CriptomonedasAPI_EF.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CriptomonedasAPI_EF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CriptosController : ControllerBase
    {
        private readonly ICriptoService _criptoService;
        public CriptosController(ICriptoService criptoService)
        {
            _criptoService = criptoService;
        }

        // GET api/<CriptoController>/5
        [HttpGet("{categoria}")]
        public async Task<IActionResult> Get(string categoria)
        {
            try
            {
                var criptos = await _criptoService.GetByCat(categoria);
                return Ok(criptos);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // PUT api/<CriptoController>/5
        [HttpPut]
        public async Task<IActionResult> Put([FromQuery] string simbolo, [FromQuery] double valorActual)
        {
            try
            {
                var updated = await _criptoService.Update(simbolo, valorActual);
                if (updated)
                {
                    return Ok(new { mensaje = "Cripto actualizada con éxito!" });
                }
                else
                {
                    return NotFound(new { mensaje = "No se encontró la cripto para actualizar." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // DELETE api/<CriptoController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cripto = await _criptoService.GetById(id);
            if (cripto != null)
            {
                try
                {
                    var deleted = await _criptoService.Delete(id);
                    if (deleted)
                    {
                        return Ok(new { mensaje = "Cripto deshabilitada con éxito!" });
                    }
                    else
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "No se pudo deshabilitar la cripto." });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = ex.ToString() });
                }
            }
            else
            {
                return NotFound(new { mensaje = "No existe una cripto con ese id" });
            }
        }
        // POST api/<CriptoController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CriptoDto cripto)
        {
            try
            {
                var inserted = await _criptoService.Insert(cripto);
                if (inserted)
                {
                    return Ok(new { mensaje = "Cripto agregada con éxito!" });
                }
                else
                {
                    return BadRequest(new { mensaje = "No se pudo agregar la cripto." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
        } 
