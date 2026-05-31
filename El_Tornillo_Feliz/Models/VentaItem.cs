namespace El_Tornillo_Feliz.Models
{
    public class VentaItem
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public double Subtotal { get; set; }
    }
}