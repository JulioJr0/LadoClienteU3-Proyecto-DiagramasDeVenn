using Lado_ClienteU3_Proyecto_DiagramasDeVenn.Models.DTOs;
using Lado_ClienteU3_Proyecto_DiagramasDeVenn.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lado_ClienteU3_Proyecto_DiagramasDeVenn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VennController : ControllerBase
    {
        public VennController(VennService service)
        {
            Service = service;
        }

        public VennService Service { get; }

        //POST api/Venn
        [HttpPost]
        public IActionResult Post(VennInputDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }
            var result = Service.CalcularDiagrama(dto);
            return Ok(result);
        }
    }
}
