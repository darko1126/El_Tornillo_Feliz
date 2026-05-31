namespace El_Tornillo_Feliz.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = "";
        public List<VentaItem> Items { get; set; } = new();
        public double Total { get; set; }
        public DateTime Fecha { get; set; }
    }
}