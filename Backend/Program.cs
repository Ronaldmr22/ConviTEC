using Backend.Models;
using Backend.Servicios;
using Backend.Persistencia;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Leer configuración de la sede
string codigo = builder.Configuration["Sede:Codigo"]
    ?? throw new InvalidOperationException("Falta el código.");

string nombre = builder.Configuration["Sede:Nombre"]
    ?? throw new InvalidOperationException("Falta el nombre.");

string rutaDatos = builder.Configuration["Sede:RutaDatos"]
    ?? throw new InvalidOperationException("Falta la ruta.");

ConfiguracionSede sede = new ConfiguracionSede(
    codigo, nombre, rutaDatos
);

builder.Services.AddSingleton(sede);

// Ruta del inventario de esta sede
string rutaInventario = Path.Combine(
    builder.Environment.ContentRootPath,
    sede.GetRutaDatos(),
    "inventario.json"
);

// Crear persistencia y cargar inventario
InventarioJson persistencia =new InventarioJson(rutaInventario);

Inventario inventario = persistencia.Cargar();

// Registrar servicios
builder.Services.AddSingleton(persistencia);
builder.Services.AddSingleton(inventario);

// ESTA PARTE ES FUNDAMENTAL
InventarioService inventarioService = new InventarioService(inventario, persistencia);
builder.Services.AddSingleton(inventarioService);

string rutaInventarioGlobal = Path.Combine(
    builder.Environment.ContentRootPath,
    sede.GetRutaDatos(),
    "inventarioGlobal.json"
);

PersistenciaInventarioGlobalJson persistenciaGlobal = new PersistenciaInventarioGlobalJson(rutaInventarioGlobal);
InventarioGlobal inventarioGlobal = persistenciaGlobal.Cargar();

builder.Services.AddSingleton(persistenciaGlobal);
builder.Services.AddSingleton(inventarioGlobal);

InventarioGlobalService inventarioGlobalService = new InventarioGlobalService(inventarioGlobal, persistenciaGlobal );
builder.Services.AddSingleton(inventarioGlobalService);

inventarioGlobalService.SincronizarInventarioLocal(inventarioService, sede.GetCodigo());
inventarioService.ConfigurarSincronizacionGlobal(inventarioGlobalService, sede.GetCodigo( ));
string rutaVentas = Path.Combine(
    builder.Environment.ContentRootPath,
    sede.GetRutaDatos(),
    "ventas.json");

builder.Services.AddSingleton(new VentasJson(rutaVentas));
builder.Services.AddSingleton<VentasService>();


// ── Pedidos, reservas y mensajería (RabbitMQ) ──
// ConfiguracionSede, InventarioService, InventarioGlobal e InventarioGlobalService
// ya se registraron arriba como instancias; aquí NO se vuelven a registrar.
builder.Services.Configure<ConfiguracionRabbit>(builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddSingleton<IBrokerMensajeria, RabbitMqBroker>();
builder.Services.AddSingleton<RegistroMensajesProcesados>();
builder.Services.AddSingleton<ServicioSincronizacion>();
builder.Services.AddSingleton<GestorReservasLocales>();
builder.Services.AddSingleton<GestorReposiciones>();
builder.Services.AddSingleton<CoordinadorReservas>();
builder.Services.AddSingleton<IRepositorioPedidos, RepositorioPedidosJson>();
builder.Services.AddSingleton<ServicioPedidos>();

//Servicio de reloj simulado y su servicio en segundo plano
builder.Services.AddSingleton<RelojSimulado>();
builder.Services.AddSingleton<AutomatizadorDistribucion>();
builder.Services.AddHostedService<RelojSegundoPlano>();


builder.Services.AddSingleton<ServicioDistribucion>(sp =>
{
    IPlanificadorRutas planificador = sp.GetRequiredService<IPlanificadorRutas>();

    IRepositorioPedidos repositorio = sp.GetRequiredService<IRepositorioPedidos>();

    ServicioPedidos servicioPedidos = sp.GetRequiredService<ServicioPedidos>();

    ConfiguracionSede sede = sp.GetRequiredService<ConfiguracionSede>();

    VentasService ventasService = sp.GetRequiredService<VentasService>();

    return new ServicioDistribucion(planificador, repositorio, servicioPedidos, sede.GetCodigo(), sede.GetRutaDatos(), ventasService);
});


// Planificador de rutas real (con grafo y algoritmo de Dijkstra)
builder.Services.AddSingleton<IPlanificadorRutas, PlanificadorRutasReal>();

// Conecta con RabbitMQ y procesa los mensajes en segundo plano
builder.Services.AddHostedService<DespachadorMensajes>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapGet("/api/sede", () => Results.Ok(new { codigo, nombre }));

app.Run();
