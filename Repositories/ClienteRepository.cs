using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly List<Cliente> _clientes = new()
    {
        new Cliente { Id = 1, Nombre = "Carlos Hernández" },
        new Cliente { Id = 2, Nombre = "María López" },
        new Cliente { Id = 3, Nombre = "Juan Pérez" }
    };

    public List<Cliente> GetAll() => _clientes;
}