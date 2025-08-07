using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TipoDeAccion
{
    public int IdTipoAccion { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? Impacto { get; set; }

    public virtual ICollection<AccionesCaosRol> AccionesCaosRol { get; set; } = new List<AccionesCaosRol>();

    public virtual ICollection<HistorialDeAcciones> HistorialDeAcciones { get; set; } = new List<HistorialDeAcciones>();
}
