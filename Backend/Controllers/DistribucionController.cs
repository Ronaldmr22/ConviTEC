using System;
using Microsoft.AspNetCore.Mvc;
using Backend.Servicios;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/distribucion")]
    public class DistribucionController : ControllerBase
    {
        private readonly ServicioDistribucion distribucion;

        public DistribucionController(ServicioDistribucion distribucion)
        {
            this.distribucion = distribucion;
        }

        [HttpGet("estado")]
        public IActionResult ObtenerEstado()
        {
            return Ok(new
            {
                salidaActiva = distribucion.HaySalidaActiva(),
                ubicacionActual = distribucion.ObtenerUbicacionActual(),
                tiempoTotalRecorrido = distribucion.ObtenerTiempoTotalRecorrido()
            });
        }

        [HttpPost("iniciar")]
        public IActionResult IniciarSalida([FromQuery] int hora)
        {
            try
            {
                distribucion.IniciarSalida(DateTime.Now, hora);

                return Ok(new
                {
                    mensaje = "Salida iniciada correctamente",
                    horaSalida = hora,
                    ubicacionActual = distribucion.ObtenerUbicacionActual()
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPost("finalizar")]
        public IActionResult FinalizarSalida()
        {
            try
            {
                distribucion.FinalizarSalida();

                return Ok(new
                {
                    mensaje = "Salida finalizada correctamente"
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpGet("siguiente")]
        public IActionResult ObtenerSiguienteEntrega()
        {
            try
            {
                var pedido = distribucion.ObtenerSiguienteEntrega();

                if (pedido == null)
                {
                    return Ok(new
                    {
                        mensaje = "No hay entregas disponibles",
                        pedido = (object?)null
                    });
                }

                return Ok(new
                {
                    id = pedido.GetId(),
                    destino = pedido.GetDestino(),
                    estado = pedido.GetEstado().ToString()
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPost("entregar/{id}")]
        public IActionResult RegistrarEntrega(string id)
        {
            try
            {
                var pedido = distribucion.ObtenerSiguienteEntrega();

                if (pedido == null)
                    return NotFound(new { error = "No hay entregas disponibles" });

                if (pedido.GetId() != id)
                {
                    return Conflict(new
                    {
                        error = "El pedido indicado no corresponde a la siguiente entrega"
                    });
                }

                distribucion.RegistrarEntrega(pedido);

                return Ok(new
                {
                    mensaje = "Pedido entregado correctamente",
                    id = pedido.GetId(),
                    destino = pedido.GetDestino(),
                    ubicacionActual = distribucion.ObtenerUbicacionActual()
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
        [HttpGet("probar-ruta")]
        public IActionResult ProbarRuta(
            [FromQuery] string origen,
            [FromQuery] string destino,
            [FromServices] IPlanificadorRutas planificador)
        {
            var resultado = planificador.CalcularRuta(origen, destino);

            return Ok(new
            {
                origen,
                destino,
                alcanzable = resultado.EsAlcanzable,
                tiempoMinutos = resultado.TiempoTotal,
                recorrido = resultado.Recorrido
            });
        }
    }
}