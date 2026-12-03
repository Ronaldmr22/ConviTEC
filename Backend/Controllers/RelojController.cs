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
            DateTime fechaHora = reloj.ObtenerFechaHora();

            return Ok(new
            {
                fechaHora = fechaHora,
                hora = fechaHora.ToString("HH:mm:ss"),
                minutosPorSegundo = reloj.ObtenerVelocidad(),
                pausado = false
            });
        }
    }
}