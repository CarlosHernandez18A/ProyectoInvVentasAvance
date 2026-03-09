using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly List<Producto> _productos = new()
    {
        new Producto { Codigo = "P001", Nombre = "Coca Cola", Categoria = "Bebidas", Precio = 35, Stock = 20, Activo = true },
        new Producto { Codigo = "P002", Nombre = "Arroz", Categoria = "Abarrotes", Precio = 25, Stock = 30, Activo = true },
        new Producto { Codigo = "P003", Nombre = "Jabón", Categoria = "Limpieza", Precio = 18, Stock = 15, Activo = true },
        new Producto { Codigo = "P004", Nombre = "Shampoo", Categoria = "Higiene", Precio = 90, Stock = 10, Activo = true }
    };

    public List<Producto> GetAll() => _productos;

    public List<Producto> Buscar(string texto, string categoria)
    {
        var query = _productos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
            query = query.Where(p => p.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                                     p.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas las categorías")
            query = query.Where(p => p.Categoria == categoria);

        return query.ToList();
    }

    public void Add(Producto producto)
    {
        _productos.Add(producto);
    }

    public void Update(Producto producto)
    {
        
    }

    public void Delete(Producto producto)
    {
        _productos.Remove(producto);
    }
}