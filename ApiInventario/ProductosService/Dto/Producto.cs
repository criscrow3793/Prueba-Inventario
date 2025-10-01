namespace ProductosService.Dto
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public string? DescripcionProducto { get; set; }
        public decimal PrecioUnitarioProducto { get; set; }
        public string? ImagenProducto { get; set; }
        public int IdCategoria { get; set; }
    }
}
