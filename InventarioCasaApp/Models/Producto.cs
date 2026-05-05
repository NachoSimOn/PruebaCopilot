using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioCasaApp.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
        public bool Perecedero { get; set; }
        public DateTime? FechaCaducidad { get; set; }
        public int Cantidad { get; set; }
    }
}