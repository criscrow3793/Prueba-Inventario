namespace StockProductosService.Dto
{
    public class StockProductoDto
    {
        public int IdStock { get; set; }
        public int IdProducto { get; set; }
        public int CantidadActual { get; set; }
        public DateTime FechaActualiza { get; set; }

        public string? ImagenProducto { get; set; }

        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public string DescripcionProducto { get; set; } = string.Empty;
        public string DescripcionCategoria { get; set; } = string.Empty;
        public decimal PrecioUnitarioProducto { get; set; }



    }
}
