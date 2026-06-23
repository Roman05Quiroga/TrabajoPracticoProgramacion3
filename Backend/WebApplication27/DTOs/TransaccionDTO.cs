namespace WebApplication27.DTOs
{
    public class TransaccionDTO
    {
        public int Id { get; set; }
        public string simbolo { get; set; }
        public decimal cantidad { get; set; }
        public decimal dinero { get; set; }
        public string accion { get; set; }

        public DateTime fechatransaccion { get; set; }
    }
}
