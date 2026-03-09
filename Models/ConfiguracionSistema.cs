using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inv_Ventas_Pro.Models;

public class ConfiguracionSistema
{
    public bool AlertasStockBajo { get; set; }
    public bool ConfirmarEliminacion { get; set; }
    public bool InicioAutomatico { get; set; }
    public decimal Impuesto { get; set; }
}