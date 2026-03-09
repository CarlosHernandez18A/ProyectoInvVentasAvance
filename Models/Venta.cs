using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inv_Ventas_Pro.Models;

public class Venta
{
    public string NumeroFactura { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public Cliente Cliente { get; set; } = new();
    public List<VentaItem> Items { get; set; } = new();

    public decimal Subtotal => Items.Sum(i => i.Subtotal);
    public decimal Impuesto { get; set; }
    public decimal Total => Subtotal + Impuesto;
}