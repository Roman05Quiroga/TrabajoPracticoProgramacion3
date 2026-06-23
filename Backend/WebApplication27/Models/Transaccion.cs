namespace WebApplication27.Models
{
    public class Transaccion
    {
        public int Id { get; set; }
        public int UsuarioID { get; set; }
        public int CriptoID { get; set; }
        public string tipo { get; set; } // "compra" o "venta"
        public decimal cantidad { get; set; }
        public decimal precio { get; set; }
        public DateTime fechatransaccion { get; set; } = DateTime.Now;
    }
}
