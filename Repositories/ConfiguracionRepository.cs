using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public class ConfiguracionRepository : IConfiguracionRepository
{
    private ConfiguracionSistema _config = new()
    {
        AlertasStockBajo = true,
        ConfirmarEliminacion = true,
        InicioAutomatico = false,
        Impuesto = 15
    };

    public ConfiguracionSistema GetConfiguracion() => _config;

    public void SaveConfiguracion(ConfiguracionSistema configuracion)
    {
        _config = configuracion;
    }
}