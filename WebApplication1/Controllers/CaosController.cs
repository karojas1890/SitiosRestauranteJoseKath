using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;



namespace WebApplication1.Controllers
{
    public class CaosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CaosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CuentaEmergencia()
        {
            var idUsuarioClaim = User.FindFirst(ClaimTypes.Name)?.Value;
            if (!int.TryParse(idUsuarioClaim, out int idUsuario))
            {
                return Unauthorized();
            }

            // Obtener una orden válida del usuario para hoy
            var ordenUsuario = await _context.Orden
                .Include(o => o.DetalleOrden)
                .Where(o => o.IdUsuario == idUsuario && o.EstadoOrden == 5 &&
                            o.HoraRecibida.HasValue && o.HoraRecibida.Value.Date == DateTime.Today)
                .OrderByDescending(o => o.HoraRecibida)
                .FirstOrDefaultAsync();

            if (ordenUsuario == null)
            {
                TempData["ErrorMessage"] = "No hay órdenes del día de hoy para este usuario.";
                return RedirectToAction("Menu", new { id = idUsuario });
            }

            // Validar si ya existe cuenta para esa orden
            var cuentaExistente = await _context.Cuenta
                .FirstOrDefaultAsync(c => c.IdOrden == ordenUsuario.IdOrden && c.Estado == 2);

            if (cuentaExistente != null)
            {
                // Redirigir al pago directo
                return RedirectToAction("PagarCuenta", "Pago", new { idCuenta = cuentaExistente.IdCuenta });
            }

            // Crear detalles
            var detalles = new List<DetalleFacturaItem>();
            foreach (var d in ordenUsuario.DetalleOrden)
            {
                var producto = await _context.Menu.FirstOrDefaultAsync(m => m.IdProducto == d.IdProducto);
                detalles.Add(new DetalleFacturaItem
                {
                    NombreProducto = producto?.Nombre ?? "Producto",
                    Cantidad = d.CantidadProducto,
                    ValorIndividual = d.ValorIndividual
                });
            }

            if (!detalles.Any())
            {
                TempData["ErrorMessage"] = "No hay detalles disponibles para generar la cuenta.";
                return RedirectToAction("Menu", new { id = idUsuario });
            }

            
            var subtotal = detalles.Sum(d => d.ValorIndividual * d.Cantidad);
            var nuevaCuenta = new Cuenta
            {
                IdOrden = ordenUsuario.IdOrden,
                Subtotal = subtotal,
                Iva = subtotal * 0.13m,
                Total = subtotal * 1.13m,
                Estado = 2,
                FechaCreacion = DateTime.Now
            };

            _context.Cuenta.Add(nuevaCuenta);

            
            var visita = await _context.Visita
                .Where(v => v.IdVisita == ordenUsuario.IdVisita)
                .FirstOrDefaultAsync();

            if (visita != null)
            {
                visita.Estado = 6;
            }

            await _context.SaveChangesAsync();

            
            return RedirectToAction("TraerTarjetas","Pagos");
        }

        public async Task<IActionResult> IrseSInPagar()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
            if (idUsuarioClaim != null && int.TryParse(idUsuarioClaim.Value, out int idUsuario))
            {
                var visitasActivas = _context.Visita
                    .Where(v => v.IdUsuario == idUsuario && v.FechaHoraSalida == null)
                    .ToList();

                foreach (var visita in visitasActivas)
                {
                    visita.FechaHoraSalida = DateTime.Now;
                    visita.Estado = 9;

                    
                    visita.EstadoAnimo = 1; 
                    visita.Satisfaccion = 1; 
                    visita.Comentarios = "Me retiré sin pagar porque había caos en el restaurante";

                    if (visita.IdSilla != null)
                    {
                        var silla = _context.Sillas.FirstOrDefault(s => s.IdSilla == visita.IdSilla);
                        if (silla != null)
                        {
                            silla.Estado = 1;
                        }
                    }
                }

                _context.SaveChanges();
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();

            return View("~/Views/Home/Index.cshtml");
        }

        [Authorize(Roles = "1")]
        public IActionResult Menu(int id)
        {
            var usuario = _context.Usuario.FirstOrDefault(u => u.IdUsuario == id);
            return View("~/Views/pages/MenuClientes.cshtml", usuario);
        }

        [HttpPost] // se pasa el objetopor parametro
        public async Task<IActionResult> InsertHistorias(HistorialDeAcciones acciones)
        {
            //valida que el modelo Historial de accion esten completos los campos 
            if (ModelState.IsValid)
            {
                
                try
                {
                    //agrega el objeto
                    _context.Add(acciones);
                    await _context.SaveChangesAsync();
                    //muestra un mensaje en la vista
                    TempData["SuccessMessage"] = "Accion registrada con exito.";
                    //retorna a la pagina que necesite
                    return View("~/Views/pages/Alertas.cshtml");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error al registrar la accion: " + ex.Message;

                }
            }
            TempData["ErrorMessage"] = "Faltan datos en el modelo";
            return View("~/Views/pages/Alertas.cshtml");
        }
    }
}
