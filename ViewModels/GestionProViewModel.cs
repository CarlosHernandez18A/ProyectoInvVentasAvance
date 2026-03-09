using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Models;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class GestionProViewModel : ObservableObject
{
    private readonly IProductoRepository _productoRepository;

    public ObservableCollection<Producto> Productos { get; } = new();
    public ObservableCollection<string> Categorias { get; } = new()
    {
        "Todas las categorías", "Bebidas", "Abarrotes", "Limpieza", "Higiene"
    };

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    [ObservableProperty]
    private string categoriaSeleccionada = "Todas las categorías";

    [ObservableProperty]
    private Producto? productoSeleccionado;

    public GestionProViewModel(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
        CargarProductos();
    }

    partial void OnTextoBusquedaChanged(string value) => Filtrar();
    partial void OnCategoriaSeleccionadaChanged(string value) => Filtrar();

    private void CargarProductos()
    {
        Productos.Clear();
        foreach (var item in _productoRepository.GetAll())
            Productos.Add(item);
    }

    private void Filtrar()
    {
        Productos.Clear();
        var lista = _productoRepository.Buscar(TextoBusqueda, CategoriaSeleccionada);

        foreach (var item in lista)
            Productos.Add(item);
    }

    [RelayCommand]
    private void NuevoProducto()
    {
        var nuevo = new Producto
        {
            Codigo = $"P{(_productoRepository.GetAll().Count + 1):000}",
            Nombre = "Nuevo Producto",
            Categoria = "Bebidas",
            Precio = 0,
            Stock = 0,
            Activo = true
        };

        _productoRepository.Add(nuevo);
        CargarProductos();
        ProductoSeleccionado = nuevo;
    }
}