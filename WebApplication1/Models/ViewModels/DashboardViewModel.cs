namespace WebApplication1.Models.ViewModels
{
    public class DashboardViewModel
    {
        // Personal
        public int Activos { get; set; }
        public int Descansando { get; set; }
        public int Inactivos { get; set; }
        public double PromedioEficiencia { get; set; }

        // Inventario
        public List<InsumoItem> InventarioCritico { get; set; }

        // Ventas
        public decimal VentasTotales { get; set; }
        public int OrdenesProcesadas { get; set; }
        public decimal PromedioPorFactura { get; set; }
        public decimal Perdidas { get; set; }

        // Satisfacción
        public double NivelSatisfaccionPromedio { get; set; }
        public int Reseñas { get; set; }

        public class InsumoItem
        {
            public string Nombre { get; set; }
            public bool Estado { get; set; } 
            public int PorcentajeDisponible { get; set; } // Suponiendo que haya campo para eso
        }
    }
}
