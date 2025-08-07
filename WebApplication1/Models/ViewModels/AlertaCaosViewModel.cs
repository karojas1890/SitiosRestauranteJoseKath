namespace WebApplication1.Models.ViewModels
{
    public class AlertaCaosViewModel
    {
        public int IdIncidente { get; set; }
        public string NombreCaos { get; set; }
        public DateTime HoraSuceso { get; set; }
        public decimal PerdidaEconomicaEstimada { get; set; }
        public int TiempoTotalDestruccion { get; set; } 
        public int ImpactoActual { get; set; } 
        public List<AccionDisponible> Acciones { get; set; }

        public class AccionDisponible
        {
            public int IdAccion { get; set; }
            public string Nombre { get; set; }
            public int? Efecto { get; set; }
        }
    }
}
