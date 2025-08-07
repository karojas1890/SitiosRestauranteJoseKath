namespace WebApplication1.Models.ViewModels
{
    public class InventarioViewModels
    {
        public class InventarioViewModel
        {
            public List<InsumoViewModel> Insumos { get; set; } = new List<InsumoViewModel>();
            public List<ActivoViewModel> Activos { get; set; } = new List<ActivoViewModel>();
        }

        public class InsumoViewModel
        {
            public string Nombre { get; set; }
            public decimal CantidadDisponible { get; set; }
            public decimal? CantidadMinima { get; set; }
            public bool Estado { get; set; }
        }

        public class ActivoViewModel
        {
            public string Nombre { get; set; }
            public int Estado { get; set; }
        }
    }
}
