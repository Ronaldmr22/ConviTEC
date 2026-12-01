using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Pedidos;
using Backend.Servicios;
using Backend.Persistencia;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControllerBase
    {
        private readonly ServicioPedidos servicioPedidos;
        private readonly InventarioService inventarioLocal;
        private readonly ConfiguracionSede sede;

        public PedidosController(
            ServicioPedidos servicioPedidos,
            InventarioService inventarioLocal,
            ConfiguracionSede sede)
        {
            this.servicioPedidos = servicioPedidos;
            this.inventarioLocal = inventarioLocal;
            this.sede = sede;
        }

        [HttpPost]
        public async Task<IActionResult> CrearPedido(
            [FromBody] CrearPedidoRequest solicitud)
        {
            if (solicitud == null ||
                string.IsNullOrWhiteSpace(solicitud.Destino) ||
                solicitud.Productos == null ||
                solicitud.Productos.Length == 0)
            {
                return BadRequest(new
                {
                    error = "Debe indicar destino y productos."
                });
            }

            Pedido pedido = new Pedido(
                sede.GetCodigo(),
                solicitud.Destino
            );

            foreach (ProductoPedidoRequest linea in solicitud.Productos)
            {
                if (linea == null ||
                    string.IsNullOrWhiteSpace(linea.Codigo) ||
                    linea.Cantidad <= 0)
                {
                    return BadRequest(new
                    {
                        error = "Producto o cantidad inválidos."
                    });
                }

                RegistroInventarioJson? registro =
                    inventarioLocal.BuscarProducto(linea.Codigo);

                if (registro == null)
                {
                    return BadRequest(new
                    {
                        error = $"Producto no encontrado: {linea.Codigo}"
                    });
                }

                Producto producto = new Producto(
                    registro.Codigo,
                    registro.Nombre,
                    registro.Descripcion,
                    registro.Categoria,
                    registro.Precio
                );

                pedido.AgregarLinea(
                    new LineaPedido(
                        producto,
                        linea.Cantidad,
                        registro.Precio
                    )
                );
            }

            ResultadoPedido resultado =
                await servicioPedidos.RegistrarPedido(pedido);

            return Ok(new
            {
                aceptado = resultado.GetAceptado(),
                idPedido = resultado.GetIdPedido(),
                mensaje = resultado.GetMensaje()
            });
        }
    }

    public class CrearPedidoRequest
    {
        public string Destino { get; set; } = string.Empty;

        public ProductoPedidoRequest[] Productos { get; set; }
            = Array.Empty<ProductoPedidoRequest>();
    }

    public class ProductoPedidoRequest
    {
        public string Codigo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}