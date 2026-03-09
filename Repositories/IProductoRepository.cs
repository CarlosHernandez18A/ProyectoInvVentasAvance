using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public interface IProductoRepository
{
    List<Producto> GetAll();
    List<Producto> Buscar(string texto, string categoria);
    void Add(Producto producto);
    void Update(Producto producto);
    void Delete(Producto producto);
}