using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class SeccionesRestaurante
{
    public int IdSeccion { get; set; }

    public int Estado { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Mesas> Mesas { get; set; } = new List<Mesas>();

    public virtual ICollection<TiposDeCaos> TiposDeCaos { get; set; } = new List<TiposDeCaos>();
}
