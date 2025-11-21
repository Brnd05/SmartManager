using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartManager.Models
{
    public class Venta
    {
        public int Id { get; set; }

        public int VendedorId { get; set; }

        public Vendedor Vendedor { get; set; }

        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; }

        public int ProductoId { get; set; }

        public Producto Producto { get; set; }
    }
}
