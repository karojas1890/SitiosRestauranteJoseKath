namespace WebApplication1.Models.ViewModels
{
    public class VentasViewModel
    {
        public decimal TotalVentas { get; set; }
        public int OrdenesProcesadas { get; set; }
        public decimal PromedioFactura { get; set; }
        public List<ProductoVentaViewModel> VentasPorProducto { get; set; } = new();
    }

    public class ProductoVentaViewModel
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
    }
}
