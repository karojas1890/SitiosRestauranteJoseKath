using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class ProductoInsumo
{
    public int IdProductoInsumo { get; set; }

    public int IdProducto { get; set; }

    public int IdInsumo { get; set; }

    public decimal Cantidad { get; set; }

    public virtual Insumo IdInsumoNavigation { get; set; } = null!;

    public virtual Menu IdProductoNavigation { get; set; } = null!;
}
