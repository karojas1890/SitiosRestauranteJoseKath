using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class IndicadoresMesero
{
    public string Usuario { get; set; } = null!;

    public int? Eficiencia { get; set; }

    public int? Energia { get; set; }

    public int? Estres { get; set; }

    public int? Carga { get; set; }

    public virtual Usuario UsuarioNavigation { get; set; } = null!;
}
