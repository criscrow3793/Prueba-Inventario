namespace StockProductosService.Dto
{
    public class StockProducto
    {
        public int IdStock { get; set; }
        public int IdProducto { get; set; }
        public int CantidadActual { get; set; }
        public DateTime FechaActualiza { get; set; }
    }
}
