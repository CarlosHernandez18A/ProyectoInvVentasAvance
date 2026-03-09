using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inv_Ventas_Pro.Models;

public class ProductoMasVendido
{
    public int Posicion { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int TotalVendidas { get; set; }
}