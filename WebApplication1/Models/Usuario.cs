using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public int IdRol { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido1 { get; set; } = null!;

    public string? Apellido2 { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Codigo { get; set; }

    public string DocumentoIdentificacion { get; set; } = null!;

    public byte Tipo { get; set; }

    public virtual ICollection<HistorialDeAcciones> HistorialDeAcciones { get; set; } = new List<HistorialDeAcciones>();

    public virtual Rol? IdRolNavigation { get; set; } = null!;

    public virtual IndicadoresMesero? IndicadoresMesero { get; set; }

    public virtual ICollection<JornadaLaboral> JornadaLaboral { get; set; } = new List<JornadaLaboral>();

    public virtual ICollection<Mesas> Mesas { get; set; } = new List<Mesas>();

    public virtual ICollection<Orden> Orden { get; set; } = new List<Orden>();

    public virtual ICollection<Tarjeta> Tarjeta { get; set; } = new List<Tarjeta>();

    public virtual ICollection<Visita> Visita { get; set; } = new List<Visita>();
}
