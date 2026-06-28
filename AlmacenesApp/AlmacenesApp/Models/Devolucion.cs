using System;
using System.Collections.Generic;
using System.Text;

namespace AlmacenesApp.Models
{
    public class Devolucion
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public string MotivoDevolucion { get; set; }
        public string TipoResolucion { get; set; } // "Reembolso" o "Crédito"
        public decimal MontoDevuelto { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string NombreCliente { get; set; }
    }
}
