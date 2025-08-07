using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;
using static WebApplication1.Models.ViewModels.InventarioViewModels;
using static WebApplication1.Models.ViewModels.VisitaViewModel;

namespace WebApplication1.Controllers
{
    public class GerenteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GerenteController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async  Task<IActionResult> IniciarOperacion(int tiempoMaximo)
        {
            var operacionActiva = await _context.Operacion
                .Where(o => o.Estado == 1)
                .OrderByDescending(o => o.FechaHoraInicio)
                .FirstOrDefaultAsync();

            if (operacionActiva != null)
            {
                TempData["ErrorMessage"] = "Ya hay una operación activa en curso.";
                return RedirectToAction("AsignarOperacion", "Gerente");
            }

           
            var nuevaOperacion = new Operacion
            {
                Estado = 1,
                FechaHoraInicio = DateTime.Now,
                FechaHoraFin = null,
                TiempoMaximo = tiempoMaximo
            };

            _context.Operacion.Add(nuevaOperacion);

            
            var insumos = _context.Insumo.ToList();
            foreach (var insumo in insumos)
            {
                insumo.Estado = true;
                insumo.Cantidad = 100;
                _context.Insumo.Update(insumo);
            }

           
            var activos = _context.Activos.ToList();
            foreach (var activo in activos)
            {
                activo.Estado = 1;
                _context.Activos.Update(activo);
            }
            var sillas = _context.Sillas.ToList();
            foreach (var silla in sillas)
            {
                silla.Estado = 1;
                _context.Sillas.Update(silla);
            }
            // Guardar todos los cambios
            _context.SaveChanges();


            TempData["TiempoMaximo"] = tiempoMaximo;
            TempData["FechaInicio"] = nuevaOperacion.FechaHoraInicio.ToString("o");
            TempData["SuccessMessage"] = "Operacion iniciada.";

            return RedirectToAction("AsignarOperacion", "Gerente");
        }

        [HttpPost]
        public async Task<IActionResult> CerrarOperacionManual()
        {
            var operacionActiva = await _context.Operacion
                .Where(o => o.Estado == 1)
                .OrderByDescending(o => o.FechaHoraInicio)
                .FirstOrDefaultAsync();

            if (operacionActiva == null)
            {
                TempData["ErrorMessage"] = "No hay operaciones abiertas.";
                return RedirectToAction("AsignarOperacion", "Gerente");
            }

            // Modifica la operacion activa
            operacionActiva.Estado = 3;
            operacionActiva.FechaHoraFin = DateTime.Now;

            // Guarda los cambios
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Operacion Cerrada.";
            return RedirectToAction("AsignarOperacion", "Gerente");
        }


        [HttpGet]
        public async Task<IActionResult> Personal()
        {
            var usuariosEnJornada = await _context.JornadaLaboral
                .Include(j => j.IdUsuarioNavigation)
                    .ThenInclude(u => u.IdRolNavigation)   // Para obtener el rol completo
                .Include(j => j.IdUsuarioNavigation)
                    .ThenInclude(u => u.IndicadoresMesero) // Para indicadores
                .Select(j => new PersonalViewModel
                {
                    Id = j.IdUsuario, 
                    Nombre = j.IdUsuarioNavigation.Nombre + " " + j.IdUsuarioNavigation.Apellido1,
                    Rol = j.IdUsuarioNavigation.IdRolNavigation != null ? j.IdUsuarioNavigation.IdRolNavigation.IdRol : 9,
                    Activo = j.Estado == 1,  
                    Eficiencia = j.IdUsuarioNavigation.IndicadoresMesero != null ? j.IdUsuarioNavigation.IndicadoresMesero.Eficiencia : (int?)null,
                    Energia = j.IdUsuarioNavigation.IndicadoresMesero != null ? j.IdUsuarioNavigation.IndicadoresMesero.Energia : (int?)null,
                    Estres = j.IdUsuarioNavigation.IndicadoresMesero != null ? j.IdUsuarioNavigation.IndicadoresMesero.Estres : (int?)null,
                    Carga = j.IdUsuarioNavigation.IndicadoresMesero != null ? j.IdUsuarioNavigation.IndicadoresMesero.Carga : (int?)null,
                })
                .ToListAsync();

            return View("~/Views/pages/Personal.cshtml", usuariosEnJornada);
        }
        public IActionResult Ventas()
        {
            //esto carga por defecto los datos semanles 
            var model = ObtenerDatosVentas("semanal");
            return View("~/Views/pages/Ventas.cshtml", model);
        }
        [HttpGet]
        public async Task<JsonResult> ObtenerDatosVentas(string periodo)
        {
            DateTime fechaInicio = periodo switch
            {
                "diario" => DateTime.Today,
                "semanal" => DateTime.Today.AddDays(-7),
                "mensual" => DateTime.Today.AddMonths(-1),
                _ => DateTime.Today.AddDays(-7)
            };

            // Total ventas sumando monto de cuentas desde fechaInicio
            var totalVentas = _context.Cuenta
                .Where(c => c.FechaCreacion >= fechaInicio)
                .Sum(c => (decimal?)c.Total) ?? 0;

            
            var ordenesProcesadas = await _context.Orden
                .CountAsync(o => o.HoraRecibida >= fechaInicio && o.EstadoOrden == 6);

            // Promedio por factura
            decimal promedioFactura = ordenesProcesadas > 0? Math.Round(totalVentas / ordenesProcesadas, 2): 0;
            
            var ventasPorProducto = _context.DetalleOrden
               .Where(d => d.IdOrdenNavigation.HoraRecibida >= fechaInicio)
               .GroupBy(d => d.IdProductoNavigation.Nombre)
               .Select(g => new
                 {
                 Producto = g.Key,
                 Total = g.Sum(x => x.CantidadProducto)
                  })
               .ToList();

            var model = new VentasViewModel
            {
                TotalVentas = totalVentas,
                OrdenesProcesadas = ordenesProcesadas,
                PromedioFactura = promedioFactura,
                VentasPorProducto = ventasPorProducto.Select(v => new ProductoVentaViewModel
                {
                    Nombre = v.Producto,
                    Cantidad = v.Total
                }).ToList()
            };

            return Json(model);
        }

        [HttpGet]
        public async Task<IActionResult> Inventario()
        {
            var insumos = await _context.Insumo
            .Select(i => new InsumoViewModel
            {
                Nombre = i.Nombre,
                CantidadDisponible = i.Cantidad,
                CantidadMinima = i.CantidadMinima,
                Estado = i.Estado 
            }).ToListAsync();

            var activos = await _context.Activos
                .Select(a => new ActivoViewModel
                {
                    Nombre = a.Descripcion,
                    Estado = a.Estado 
                }).ToListAsync();

            var model = new InventarioViewModel
            {
                Insumos = insumos,
                Activos = activos
            };

            return View("~/Views/pages/Inventario.cshtml", model);
        }
        [HttpPost]
        public async Task<JsonResult> CerrarOperacion()
        {
            try
            {

                var operacion = await _context.Operacion.FirstOrDefaultAsync(o => o.Estado == 1);

                if (operacion == null)
                {
                    return Json(new { success = false, message = "No hay ninguna operación abierta." });
                }


                operacion.Estado = 3;
                operacion.FechaHoraFin = DateTime.Now;
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "La operación ha Finalizado." });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al cerrar la operación: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> AsignarOperacion()
        {
            var secciones = await _context.SeccionesRestaurante
              .Where(s => s.Estado == 1 && new[] { 2, 3, 4 }.Contains(s.IdSeccion))
               .Include(s => s.Mesas)
               .ThenInclude(m => m.MeseroAsignadoNavigation)
               .ToListAsync();

            
            foreach (var seccion in secciones)
            {
                seccion.Mesas = seccion.Mesas.Where(m => m.Estado == 1).ToList();
            }


            var meseros = await _context.JornadaLaboral
                .Where(j => j.Estado == 1 && j.IdUsuarioNavigation.IdRol == 3)
                .Select(j => new Mesero
                {
                    Id = j.IdUsuario,
                    NombreCompleto = j.IdUsuarioNavigation.Nombre + " " + j.IdUsuarioNavigation.Apellido1
                })
                .Distinct()
                .ToListAsync();

            var vm = new AsignacionOperacionViewModel
            {
                Secciones = secciones,
                Meseros = meseros
            };

            return View("~/Views/pages/InicioOperecion.cshtml", vm);
        }


        [HttpPost]
        public async Task<IActionResult> AsignarMeseroASeccion(int idSeccion, int idMesero)
        {
            var mesas = await _context.Mesas
                .Where(m => m.IdSeccion == idSeccion)
                .ToListAsync();

            foreach (var mesa in mesas)
            {
                mesa.MeseroAsignado = idMesero;
                mesa.FechaUltimaActualizacion = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            
            TempData["SuccessMessage"] = "Mesero asignado correctamente a todas las mesas de la sección.";
            return RedirectToAction("AsignarOperacion","Gerente");
        }
        public async Task<IActionResult> ResumenGeneral()
        {
            var fechaHoy = DateTime.Today;

            // Personal
            var jornadas = await _context.JornadaLaboral.ToListAsync();
            var activos = jornadas.Count(j => j.Estado == 1);
            var descansando = jornadas.Count(j => j.Estado == 5);
            var inactivos = jornadas.Count(j => j.Estado == 0);
            var eficiencia = jornadas.Where(j => j.Estado == 1 && j.IndiceEficiencia.HasValue).Average(j => j.IndiceEficiencia) ?? 0;

            // Inventario crítico
            var insumos = await _context.Insumo.ToListAsync();

            var inventario = insumos.Select(i => new DashboardViewModel.InsumoItem
            {
                Nombre = i.Nombre,
                Estado = i.Estado,
                PorcentajeDisponible = i.CantidadMinima > 0
              ? (int)Math.Min(100, Math.Round((double)(i.Cantidad / i.CantidadMinima * 100), 2))
                : 0
            }).ToList();

            // Ventas del día
            var cuentasHoy = await _context.Cuenta
                .Where(c => c.Estado == 1 && c.FechaCreacion.HasValue && c.FechaCreacion.Value.Date == fechaHoy)
                .ToListAsync();
            var totalVentas = cuentasHoy.Sum(c => c.Total);

            // Ordenes procesadas
            var ordenesHoy = await _context.Orden
                .Where(o => o.EstadoOrden == 6 && o.HoraRecibida.HasValue && o.HoraRecibida.Value.Date == fechaHoy)
                .ToListAsync();
            var ordenesProcesadas = ordenesHoy.Count();
            var promedioPorFactura = ordenesProcesadas > 0 ? totalVentas / ordenesProcesadas : 0;

            // Perdidas
            var perdidas = await (from h in _context.HistorialDeCaos
                                  join c in _context.TiposDeCaos on h.IdCaos equals c.IdCaos
                                  where h.HoraSuceso.Date == fechaHoy
                                  select c.PerdidaEconomicaEstimada).ToListAsync();
            var totalPerdidas = perdidas.Sum();

            // Satisfacción
            var visitasHoy = await _context.Visita.Where(v => v.FechaHoraIngreso.Date == fechaHoy).ToListAsync();
            var nivelSatisfaccion = visitasHoy.Any() ? visitasHoy.Average(v => v.Satisfaccion) : 0;
            var cantidadReseñas = visitasHoy.Count(v => !string.IsNullOrEmpty(v.Comentarios));

            // ViewModel
            var model = new DashboardViewModel
            {
                Activos = activos,
                Descansando = descansando,
                Inactivos = inactivos,
                PromedioEficiencia = Math.Round(eficiencia, 2),
                InventarioCritico = inventario,
                VentasTotales = totalVentas,
                OrdenesProcesadas = ordenesProcesadas,
                PromedioPorFactura = Math.Round(promedioPorFactura, 2),
                Perdidas = totalPerdidas,
                NivelSatisfaccionPromedio = (double)Math.Round((decimal)nivelSatisfaccion, 1),
                Reseñas = cantidadReseñas
            };

            return View("~/Views/pages/ResumenGeneral.cshtml", model);
        }
        [HttpGet]
        public async Task<IActionResult> Alertas()
        {
            int rolActual = 4; 

            var incidentes = await _context.HistorialDeCaos
                .Where(h => h.Resultado == true)
                .Include(h => h.IdCaosNavigation)
                    .ThenInclude(c => c.AccionesCaosRol.Where(a => a.IdRolAutorizado == rolActual))
                        .ThenInclude(a => a.IdAccionNavigation)
                .ToListAsync();

            var viewModel = incidentes.Select(incidente =>
            {
                var caos = incidente.IdCaosNavigation;

                // Calcular el impacto actual del caos
                var segundosTranscurridos = (DateTime.Now - incidente.HoraSuceso).TotalSeconds;
                var porcentajeImpacto = caos.TiempoTotalDestruccion > 0
                    ? (int)Math.Min(100, Math.Round((segundosTranscurridos / caos.TiempoTotalDestruccion) * 100))
                    : 0;

                var accionesDisponibles = caos.AccionesCaosRol
                    .Where(a => a.IdRolAutorizado == rolActual)
                    .Select(a => new AlertaCaosViewModel.AccionDisponible
                    {
                        IdAccion=a.IdAccion,
                        Nombre = a.IdAccionNavigation.Descripcion,
                        Efecto = a.IdAccionNavigation.Impacto
                        
                    })
                    .ToList();

                return new AlertaCaosViewModel
                {
                    IdIncidente = incidente.IdIncidente,
                    NombreCaos = caos.Nombre,
                    HoraSuceso = incidente.HoraSuceso,
                    PerdidaEconomicaEstimada = caos.PerdidaEconomicaEstimada,
                    TiempoTotalDestruccion = caos.TiempoTotalDestruccion,
                    ImpactoActual = porcentajeImpacto,
                    Acciones = accionesDisponibles
                };
            }).ToList();

            return View("~/Views/pages/Alertas.cshtml", viewModel);
        }


        [HttpPost]
      
        public async Task<IActionResult> RegistrarAccion([FromBody] HistorialAccionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Datos inválidos." });
            }

            try
            {

                var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
                if (idUsuarioClaim == null)
                {
                    return Json(new { success = false, message = "No se pudo identificar el usuario." });
                }

                var historial = new HistorialDeAcciones
                {
                    IdIncidente = model.IdIncidente,
                    IdAccion = model.IdAccion,
                    Estado = 1, 
                    Efectividad = 1,
                    IdUsuario = int.Parse(idUsuarioClaim),
                    HoraSuceso = DateTime.Now 
                };

                _context.HistorialDeAcciones.Add(historial);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Clientes()
        {
            var visitas = await _context.Visita
                .Include(v => v.IdUsuarioNavigation)
                .Where(v => v.Satisfaccion.HasValue && v.EstadoAnimo.HasValue && !string.IsNullOrEmpty(v.Comentarios))
                .ToListAsync();

            var reseñas = visitas.Select(v => new ReseñaClienteViewModel
            {
                NombreCliente = $"{v.IdUsuarioNavigation.Nombre} {v.IdUsuarioNavigation.Apellido1}",
                Estrellas = v.Satisfaccion ?? 0,
                Comentario = v.Comentarios ?? ""
            }).ToList();

            double promedioSatisfaccion = visitas.Average(v => v.Satisfaccion ?? 0);
            double promedioEstrellas = promedioSatisfaccion; 
            TimeSpan promedioEspera = TimeSpan.FromMinutes(16); 

            var animoDistribucion = visitas
                .GroupBy(v => v.EstadoAnimo)
                .ToDictionary(g => EstadoAnimoTexto(g.Key), g => g.Count());

            var viewModel = new VistaClientesViewModel
            {
                Reseñas = reseñas,
                Estadisticas = new EstadisticasSatisfaccionViewModel
                {
                    PromedioSatisfaccion = promedioSatisfaccion,
                    PromedioEstrellas = promedioEstrellas,
                    TiempoPromedioEspera = $"{promedioEspera.Minutes}min",
                    EstadoAnimoDistribucion = animoDistribucion
                }
            };

            return View("~/Views/pages/Clientes.cshtml", viewModel);
        }

        private string EstadoAnimoTexto(int? estado)
        {
            return estado switch
            {
                1 => "Furioso",
                2 => "Molesto",
                3 => "Neutro",
                4 => "Descontento",
                5 => "Contento",
                _ => "Desconocido"
            };
        }

    }
}

