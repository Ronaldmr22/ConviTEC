using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Pedidos;
using Backend.Servicios;

namespace Backend.Controllers;

public record ProductoPedidoRequest(
    [Required] string CodigoProducto,
    [Range(1, int.MaxValue)] int Cantidad);

public record RegistrarPedidoRequest(
    [Required] string Destino,
    [Required, MinLength(1)] ProductoPedidoRequest[] Productos);

[ApiController]
[Route("api/pedidos")]

public class PedidosController : ControllerBase
{
    private readonly ServicioPedidos servicioPedidos;
    private readonly ConfiguracionSede sede;
    private readonly InventarioService inventarioService;

    public PedidosController(
        ServicioPedidos servicioPedidos,
        ConfiguracionSede sede,
        InventarioService inventarioService)
    {
        this.servicioPedidos = servicioPedidos;
        this.sede = sede;
        this.inventarioService = inventarioService;
    }

    private static string? ResolverDestino(string destino)
    {
        return destino.Trim().ToUpperInvariant() switch
        {
            "LIB" => "LIB",
            "ALA" => "ALA",
            "SJO" => "SJO",
            "LIM" => "LIM",
            "1" => "Cañas",
            "3" => "Orotina",
            "4" => "Puntarenas",
            "5" => "Heredia",
            "7" => "Cartago",
            "8" => "Guápiles",
            "9" => "Turrialba",
            "10" => "Paraíso",
            "11" => "Siquirres",
            _ => null
        };
    }
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarPedidoRequest solicitud)
    {
        string? destino = ResolverDestino(solicitud.Destino);
        if (destino is null)
        {
            return BadRequest(new
            {
                aceptado = false,
                mensaje = "El destino seleccionado no es válido."
            });
        }
        var pedido = new Pedido(sede.GetCodigo(), destino);

        foreach (var linea in solicitud.Productos)
        {
            var registro = inventarioService.BuscarProducto(linea.CodigoProducto.Trim());

            if (registro is null)
            {
                return BadRequest(new
                {
                    aceptado = false,
                    mensaje = $"El producto {linea.CodigoProducto} no está en el catálogo local."
                });
            }

            // El precio de la línea sale del catálogo de la sede.
            var producto = new Producto(
                registro.Codigo,
                registro.Nombre,
                registro.Descripcion,
                registro.Categoria,
                registro.Precio);

            pedido.AgregarLinea(new LineaPedido(producto, linea.Cantidad, registro.Precio));
        }
        // El servicio de reservas se conectará aquí cuando esté integrado.
        var resultado = await servicioPedidos.RegistrarPedido(pedido);

        var respuesta = new
        {
            aceptado = resultado.GetAceptado(),
            idPedido = resultado.GetIdPedido(),
            mensaje = resultado.GetMensaje()
        };

        if (!respuesta.aceptado)
        {
            return BadRequest(respuesta);
        }

        return Ok(respuesta);
    }
    [HttpGet]
    public IActionResult ObtenerHistorial()
    {
        object[] pedidos = [];

        servicioPedidos.ObtenerHistorial().Recorrer(dato =>
        {
            var pedido = (Pedido)dato;
            object[] productos = [];

            // Prepara los productos que se mostrarán en el detalle.
            pedido.GetLineas().Recorrer(datoLinea =>
            {
                var linea = (LineaPedido)datoLinea;
                var producto = linea.GetProducto();

                Array.Resize(ref productos, productos.Length + 1);
                productos[^1] = new
                {
                    codigoProducto = producto.GetCodigo(),
                    nombreProducto = producto.GetNombre(),
                    cantidad = linea.GetCantidad(),
                    precioUnitario = linea.GetPrecioUnitario(),
                    sedeProveedora = linea.GetSedeProveedora()
                };
            });

            Array.Resize(ref pedidos, pedidos.Length + 1);
            pedidos[^1] = new
            {
                idPedido = pedido.GetId(),
                fecha = pedido.GetFechaCreación(),
                destino = pedido.GetDestino(),
                estado = pedido.GetEstado().ToString(),
                montoTotal = pedido.CalcularTotal(),
                motivoRechazo = pedido.GetMotivoRechazo(),
                productos
            };
        });

        return Ok(pedidos);
    }

    [HttpGet("pendientes")]
    public IActionResult ObtenerPendientes()
    {
        object[] pendientes = [];

        // Recorre la cola sin retirar pedidos.
        var cola = servicioPedidos.ObtenerPendientes();

        for (var nodo = cola.GetHead(); nodo is not null; nodo = nodo.GetNext())
        {
            var pedido = (Pedido)nodo.GetData();

            if (pedido.GetEstado() != EstadoPedido.Confirmado)
            {
                continue;
            }

            object[] productos = [];
            pedido.GetLineas().Recorrer(datoLinea =>
            {
                var linea = (LineaPedido)datoLinea;

                Array.Resize(ref productos, productos.Length + 1);
                productos[^1] = new
                {
                    nombreProducto = linea.GetProducto().GetNombre(),
                    cantidad = linea.GetCantidad()
                };
            });

            Array.Resize(ref pendientes, pendientes.Length + 1);
            pendientes[^1] = new
            {
                idPedido = pedido.GetId(),
                destino = pedido.GetDestino(),
                productos
            };
        }

        return Ok(pendientes);
    }
    
    [HttpPost("{id}/cancelar")]
    public async Task<IActionResult> Cancelar(string id)
    {
        bool cancelado = await servicioPedidos.CancelarPedidoAsync(id);

        if (!cancelado)
        {
            return BadRequest(new
            {
                aceptado = false,
                mensaje = "No se pudo cancelar el pedido. Verifique su estado o las devoluciones pendientes."
            });
        }

        return Ok(new
        {
            aceptado = true,
            mensaje = "Pedido cancelado correctamente."
        });
    }
}