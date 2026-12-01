using System;
using Backend.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/reloj")]
    public class RelojController : ControllerBase
    {
        private readonly RelojSimulado reloj;

        public RelojController(RelojSimulado reloj)
        {
            this.reloj = reloj;
        }

        [HttpGet]
        public IActionResult ObtenerEstado()
        {
            return Ok(new
            {
                fechaHora = reloj.ObtenerFechaHora(),
                pausado = reloj.EstaPausado(),
                minutosPorSegundo = 10
            });
        }

        [HttpPost("pausar")]
        public IActionResult Pausar()
        {
            reloj.Pausar();

            return Ok(new
            {
                mensaje = "Reloj pausado correctamente",
                fechaHora = reloj.ObtenerFechaHora(),
                pausado = reloj.EstaPausado()
            });
        }

        [HttpPost("reanudar")]
        public IActionResult Reanudar()
        {
            reloj.Reanudar();

            return Ok(new
            {
                mensaje = "Reloj reanudado correctamente",
                fechaHora = reloj.ObtenerFechaHora(),
                pausado = reloj.EstaPausado()
            });
        }
    }
}