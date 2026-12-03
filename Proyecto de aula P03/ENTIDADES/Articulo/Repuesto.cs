using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTIDADES
{
    public class Repuesto : Articulo
    {
        public decimal Cantidad { get; set; }
        public Proveedor Proveedor { get; set; }
    }
}
