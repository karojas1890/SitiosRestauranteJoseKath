using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using BCrypt;
//nuevo en la linea 41 hash
namespace WebApplication1.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CrearCuenta()
        {
            return View();
        }
        [HttpGet]

        public async Task<IActionResult> Roles()
        {

            var roles = await _context.Rol
                .Where(r => r.IdRol == 2 || r.IdRol == 3)
                .ToListAsync();

          
            return View(roles);
        }
        [HttpPost]
        public async Task<IActionResult> CrearCuenta(Usuario cliente)
        {
            
            var existe = await _context.Usuario
                .AnyAsync(u => u.DocumentoIdentificacion == cliente.DocumentoIdentificacion);

            if (existe)
            {
                
                TempData["ErrorMessage"] = "Ya existe una cuenta activa para esa cedula.";
                return View("~/Views/pages/CrearCuentaCliente.cshtml", cliente);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    cliente.Password = BCrypt.Net.BCrypt.HashPassword(cliente.Password);
                    _context.Add(cliente);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cuenta creada exitosamente.";
                    return View("~/Views/pages/CrearCuentaCliente.cshtml");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error al crear la cuenta: " + ex.Message;
                   
                }
            }
            TempData["ErrorMessage"] = "Error al crear la cuenta.";
            return View("~/Views/pages/CrearCuentaCliente.cshtml");
        }
        [HttpPost]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
            {
                return View("~/Views/pages/GestionPersonal.cshtml"); 
            }

            _context.Usuario.Remove(usuario);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Usuario eliminado correctamente.";
            return View("~/Views/pages/GestionPersonal.cshtml");
        }
        [HttpPost]
        public async Task<IActionResult> CrearCuentaEmpleado(Usuario cliente)
        {

            var existe = await _context.Usuario
                .AnyAsync(u => u.DocumentoIdentificacion == cliente.DocumentoIdentificacion);

            if (existe)
            {

                TempData["ErrorMessage"] = "Ya existe una cuenta activa para esa cedula.";
                return View("\"~/Views/pages/GestionPersonal.cshtml");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    cliente.Password = BCrypt.Net.BCrypt.HashPassword(cliente.Password);
                    _context.Add(cliente);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cuenta creada exitosamente.";
                    return View("~/Views/pages/GestionPersonal.cshtml");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error al crear la cuenta: " + ex.Message;

                }
            }
            TempData["ErrorMessage"] = "Error al crear la cuenta.";
            return View("~/Views/pages/GestionPersonal.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> EditarEmpleado(Usuario empleadoEditado)
        {
           

            var empleadoExistente = await _context.Usuario
                .FirstOrDefaultAsync(u => u.DocumentoIdentificacion == empleadoEditado.DocumentoIdentificacion);

            if (empleadoExistente == null)
            {
                TempData["ErrorMessage"] = "Empleado no encontrado.";
                return View("~/Views/pages/GestionPersonal.cshtml");
            }

            try
            {
                
                if (!string.IsNullOrWhiteSpace(empleadoEditado.Nombre))
                    empleadoExistente.Nombre = empleadoEditado.Nombre;

                if (!string.IsNullOrWhiteSpace(empleadoEditado.Apellido1))
                    empleadoExistente.Apellido1 = empleadoEditado.Apellido1;

                if (!string.IsNullOrWhiteSpace(empleadoEditado.Apellido2))
                    empleadoExistente.Apellido2 = empleadoEditado.Apellido2;

                if (empleadoEditado.IdRol != 0)
                    empleadoExistente.IdRol = empleadoEditado.IdRol;

                if (!string.IsNullOrWhiteSpace(empleadoEditado.Telefono))
                    empleadoExistente.Telefono = empleadoEditado.Telefono;

                if (!string.IsNullOrWhiteSpace(empleadoEditado.Email))
                    empleadoExistente.Email = empleadoEditado.Email;

                if (!string.IsNullOrWhiteSpace(empleadoEditado.Usuario1))
                    empleadoExistente.Usuario1 = empleadoEditado.Usuario1;

                // Solo actualiza la contraseña si se envió una nueva
                if (!string.IsNullOrWhiteSpace(empleadoEditado.Password))
                {
                    empleadoExistente.Password = BCrypt.Net.BCrypt.HashPassword(empleadoEditado.Password);
                }

                _context.Update(empleadoExistente);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Empleado actualizado correctamente.";
                return View("~/Views/pages/GestionPersonal.cshtml");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al actualizar el empleado: " + ex.Message;
                return View("~/Views/pages/GestionPersonal.cshtml");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarEmpleado([FromBody] Usuario uss)
        {
            try
            {
                var usuario = await _context.Usuario
                             .FirstOrDefaultAsync(u => u.DocumentoIdentificacion == uss.DocumentoIdentificacion);

                if (usuario == null)
                {
                    return Json(new { success = false, message = "Usuario no encontrado." });
                }

                _context.Usuario.Remove(usuario);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Usuario eliminado correctamente." });
            }
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = "Error al eliminar: " + ex.ToString() });
            }
        }



        [HttpGet]
        public async Task<IActionResult> ObtenerUsuariosEmpleados()
        {
            var usuarios = await _context.Usuario
                .Include(u => u.IdRolNavigation)
                .Where(u => u.IdRol == 2 || u.IdRol == 3)
                .Select(u => new
                {
                    u.DocumentoIdentificacion,
                    u.Nombre,
                    u.Apellido1,
                    u.Apellido2,
                    Puesto = u.IdRolNavigation.Descripcion,
                    u.Telefono,
                    u.Email,
                    u.Usuario1
                    
                    
                })
                .ToListAsync();

            return Json(usuarios);
        }
    }
}
