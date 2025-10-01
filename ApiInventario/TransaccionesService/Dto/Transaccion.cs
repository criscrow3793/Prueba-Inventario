using System.Data;

namespace TransaccionesService.Dto
{
    public class Transaccion
    {
        public int IdTransaccion { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaTransaccion { get; set; }
        public string ClienteId { get; set; }
        public string TipoTransaccion { get; set; }
        public decimal PrecioTotal { get; set; }
    }
}
