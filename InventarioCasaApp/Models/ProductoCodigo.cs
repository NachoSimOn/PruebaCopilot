using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioCasaApp.Models
{
    public class ProductoCodigo
    {
        public int CodigoId { get; set; }
        public int ProductoId { get; set; }
        public string CodigoBarras { get; set; } = "";
    }
}