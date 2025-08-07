// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Service;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

public class AuthController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly EmailService _emailService;
    public AuthController(ApplicationDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }
    [HttpGet("/Login")]
    public IActionResult Login()
    {
        if (TempData["ErrorMessage"] == null)
        {
            TempData["ErrorMessage"] = "Primero inicia sesion para continuar.";
        }
        return View("~/Views/pages/LoginCliente.cshtml");
    }
    [HttpGet("/AccesoDenegado")]
    public IActionResult Denegado()
    {
       
        return View("~/Views/pages/AccesoDenegado.cshtml");
    }
    public IActionResult LoginCliente()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> RecuperarContrasena(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["ErrorMessage"] = "Debe ingresar un correo válido.";
            return View("~/Views/pages/RecuperarContrasena.cshtml"); 
        }

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario != null)
        {
            
            HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);

            
            return View("~/Views/pages/Restablecer.cshtml");
        }
        else
        {
            TempData["ErrorMessage"] = "El correo no está registrado.";
            return View("~/Views/pages/RecuperarContrasena.cshtml"); // Muestra la misma vista con error
        }
    }
    [HttpPost]
    public async Task<IActionResult> Restablecer(string newPassword)
    {
      
        var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

        if (idUsuario == null)
        {
            TempData["ErrorMessage"] = "Algo salio mal intente denuevo.";
            return View("~/Views/pages/RecuperarContrasena.cshtml");
        }

        
        var usuario = await _context.Usuario.FindAsync(idUsuario);

       

        
        string contrasenaHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

      
        usuario.Password = contrasenaHash;

        
        await _context.SaveChangesAsync();

        
        HttpContext.Session.Remove("UsuarioId");

        
        return RedirectToAction("Index","Home"); 
    }

    [HttpPost]
    public async Task<IActionResult> LoginCliente(string username, string password, string tipo = "cliente")
    {
        var code = new Random().Next(0, 1000000).ToString("D6");

        var usuario = await _context.Usuario
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u => u.Usuario1 == username);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.Password))
        {
            TempData["ErrorMessage"] = "Credenciales no son válidas.";
            string viewName = tipo == "gerente"
                ? "~/Views/pages/LoginGerente.cshtml"
                : "~/Views/pages/LoginCliente.cshtml";
            return View(viewName);
        }
        //esta validacion es para que el cliente no pueda hacer login
        //sino el gerente no inicia opereacion
        if (usuario.IdRol==1)
        {
            var operacionActiva = await _context.Operacion
                .Where(o => o.Estado == 1)
                .OrderByDescending(o => o.FechaHoraInicio)
                .FirstOrDefaultAsync();

            if (operacionActiva == null)
            {
                TempData["ErrorMessage"] = "El restaurante se encuentra cerrado en este momento, Gracias por su comprencion";
                return View("~/Views/pages/LoginCliente.cshtml");
            }
        }
        usuario.Codigo = code;
        _context.Usuario.Update(usuario);
        _context.SaveChanges();

        _emailService.SendCode(usuario.Email, code);
        HttpContext.Session.SetInt32("UserId", usuario.IdUsuario);

        return View("~/Views/pages/ValidarPorCorreo.cshtml", usuario);
    }



    [HttpPost]
    public async Task<IActionResult> ValidarCodigo(int id, string Codigo)
    {
        var usuario = _context.Usuario.FirstOrDefault(u => u.IdUsuario == id);

        if (usuario == null)
        {
            TempData["ErrorMessage"] = "Usuario no encontrado.";
            return RedirectToAction("Login");
        }

        if (usuario.Codigo != Codigo)
        {
            TempData["ErrorMessage"] = "El codigo ingresado no es valido.";
            return View("~/Views/pages/ValidarPorCorreo.cshtml", usuario);
        }
        
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, usuario.IdUsuario.ToString()),
        new Claim(ClaimTypes.Role, usuario.IdRol.ToString())
    };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (usuario.IdRol == 1) // Cliente
        {
            var nuevaVisita = new Visita
            {
                IdUsuario = usuario.IdUsuario,
                Estado = 1,
                FechaHoraIngreso = DateTime.Now
            };
            _context.Visita.Add(nuevaVisita);
            _context.SaveChanges();

            return RedirectToAction("LoginC", new { id = usuario.IdUsuario });
        }
        else if (usuario.IdRol == 4) 
        {
            return RedirectToAction("AsignarOperacion","Gerente");
        }

        
        return RedirectToAction("Index", "Home");
    }
    [Authorize(Roles="4")]
    public IActionResult LoginGe()
    {
        return View("~/Views/pages/InicioOperecion.cshtml");
    }
    [Authorize(Roles = "1")]
    public IActionResult LoginC(int id)
    {
        var usuario = _context.Usuario.FirstOrDefault(u => u.IdUsuario == id);
        return View("~/Views/pages/MenuClientes.cshtml", usuario);
    }

    public async Task<IActionResult> Logout()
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
                visita.Estado = 8;

                //validacion veficar si se fue sin pagar 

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

        // Redirige al login
        return View("~/Views/Home/Index.cshtml");
    }
    public async Task<IActionResult> LogoutGerente()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();

        // Redirige al login
        return View("~/Views/Home/Index.cshtml");
    }

    [HttpGet]
    public IActionResult ObtenerEstadoOperacion()
    {
        var operacionActiva = _context.Operacion
            .OrderByDescending(o => o.FechaHoraInicio)
            .FirstOrDefault();

        if (operacionActiva != null)
        {
            return Json(new { estado = operacionActiva.Estado });
        }

        return Json(new { estado = -1 }); 
    }

}
