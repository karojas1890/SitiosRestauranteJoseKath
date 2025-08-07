namespace WebApplication1.Models.ViewModels
{
    public class AsignacionOperacionViewModel
    {

        public List<SeccionesRestaurante> Secciones { get; set; } = new();
        public List<Mesero> Meseros { get; set; } = new();

    }
    public class Mesero
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
    }

}
