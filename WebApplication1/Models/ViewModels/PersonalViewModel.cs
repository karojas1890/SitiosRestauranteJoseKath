namespace WebApplication1.Models.ViewModels
{
    public class PersonalViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Rol { get; set; }
        public bool Activo { get; set; }

        public int? Eficiencia { get; set; }
        public int? Energia { get; set; }
        public int? Estres { get; set; }
        public int? Carga { get; set; }
    }
}
