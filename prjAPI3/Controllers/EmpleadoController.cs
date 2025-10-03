using Microsoft.AspNetCore.Mvc;
using prjAPI3.Data;
using prjAPI3.Models.catEmpleados;

namespace prjAPI3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;

        public EmpleadoController(clsCatEmpleadosData empleadoData)
        {
            _objEmpleadoData = empleadoData;
        }


        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<clsCatEmpleados> Lista = await _objEmpleadoData.ListaEmpleados();
            return StatusCode(StatusCodes.Status200OK, Lista);
        }

        [HttpGet("{IdEmpleado}")]
        public async Task<IActionResult> obtener (int IdEmpleado)
        {
            clsCatEmpleados objEmpleado = await _objEmpleadoData.ObtenerEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, objEmpleado);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] clsCatEmpleados pobjEmpleado)
        {
            bool respuesta = await _objEmpleadoData.CrearEmpleado(pobjEmpleado);
            return StatusCode(StatusCodes.Status200OK, new {isSuccess = respuesta});
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] clsCatEmpleados pobjEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EditarEmpleado(pobjEmpleado);
            return StatusCode(StatusCodes.Status200OK, new {isSuccess = respuesta});

        }

        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, new {isSuccess = respuesta});

        }
    }
}
