namespace TransaccionesService.Dto
{
    public class TransaccionDto
    {
        public int IdTransaccion { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaTransaccion { get; set; }
        public string ClienteId { get; set; }
        public string TipoTransaccion { get; set; }
        public decimal PrecioTotal { get; set; }

        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public string? DescripcionProducto { get; set; }
        public decimal PrecioUnitarioProducto { get; set; }

        public int IdCategoria { get; set; }
        public string DescripcionCategoria { get; set; } = string.Empty;


    }
}
