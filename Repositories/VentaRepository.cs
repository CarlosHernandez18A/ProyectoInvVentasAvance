using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public class VentaRepository : IVentaRepository
{
    private readonly List<Venta> _ventas = new();

    public List<Venta> GetAll() => _ventas;

    public void Add(Venta venta)
    {
        _ventas.Add(venta);
    }

    public List<ProductoMasVendido> GetProductosMasVendidos()
    {
        return _ventas
            .SelectMany(v => v.Items)
            .GroupBy(i => i.Nombre)
            .Select((g, index) => new ProductoMasVendido
            {
                Posicion = index + 1,
                NombreProducto = g.Key,
                Categoria = "General",
                TotalVendidas = g.Sum(x => x.Cantidad)
            })
            .OrderByDescending(x => x.TotalVendidas)
            .Select((x, i) =>
            {
                x.Posicion = i + 1;
                return x;
            })
            .ToList();
    }
}