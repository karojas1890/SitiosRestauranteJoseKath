namespace WebApplication1.Models.ViewModels
{
    public class VisitaViewModel
    {
        public class ReseñaClienteViewModel
        {
            public string NombreCliente { get; set; } = string.Empty;
            public int Estrellas { get; set; }
            public string Comentario { get; set; } = string.Empty;
        }

        public class EstadisticasSatisfaccionViewModel
        {
            public double PromedioSatisfaccion { get; set; }
            public double PromedioEstrellas { get; set; }
            public string TiempoPromedioEspera { get; set; } = string.Empty;
            public Dictionary<string, int> EstadoAnimoDistribucion { get; set; } = new();
        }

        public class VistaClientesViewModel
        {
            public List<ReseñaClienteViewModel> Reseñas { get; set; } = new();
            public EstadisticasSatisfaccionViewModel Estadisticas { get; set; } = new();
        }

    }
}
