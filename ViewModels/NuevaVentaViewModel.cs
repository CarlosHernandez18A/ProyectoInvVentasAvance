
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Models;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class NuevaVentaViewModel : ObservableObject
{
    private readonly IProductoRepository _productoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IVentaRepository _ventaRepository;
    private readonly IConfiguracionRepository _configRepository;
    private readonly MainViewModel _mainViewModel;

    public ObservableCollection<Cliente> Clientes { get; } = new();
    public ObservableCollection<Producto> ProductosFiltrados { get; } = new();
    public ObservableCollection<VentaItem> Carrito { get; } = new();

    [ObservableProperty]
    private Cliente? clienteSeleccionado;

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    [ObservableProperty]
    private Producto? productoSeleccionado;

    public decimal SubtotalGeneral => Carrito.Sum(x => x.Subtotal);
    public decimal Impuesto => SubtotalGeneral * (_configRepository.GetConfiguracion().Impuesto / 100m);
    public decimal Total => SubtotalGeneral + Impuesto;

    public NuevaVentaViewModel(
        IProductoRepository productoRepository,
        IClienteRepository clienteRepository,
        IVentaRepository ventaRepository,
        IConfiguracionRepository configRepository,
        MainViewModel mainViewModel)
    {
        _productoRepository = productoRepository;
        _clienteRepository = clienteRepository;
        _ventaRepository = ventaRepository;
        _configRepository = configRepository;
        _mainViewModel = mainViewModel;

        foreach (var c in _clienteRepository.GetAll())
            Clientes.Add(c);

        RefrescarProductos();
    }

    partial void OnTextoBusquedaChanged(string value)
    {
        RefrescarProductos();
    }

    private void RefrescarProductos()
    {
        ProductosFiltrados.Clear();

        var productos = _productoRepository.Buscar(TextoBusqueda, "Todas las categorías")
            .Where(p => p.Activo && p.Stock > 0)
            .ToList();

        foreach (var p in productos)
            ProductosFiltrados.Add(p);
    }

    [RelayCommand]
    private void AgregarProducto()
    {
        if (ProductoSeleccionado is null)
            return;

        var existente = Carrito.FirstOrDefault(x => x.Nombre == ProductoSeleccionado.Nombre);

        if (existente is not null)
        {
            existente.Cantidad++;
        }
        else
        {
            var item = new VentaItem
            {
                Nombre = ProductoSeleccionado.Nombre,
                Precio = ProductoSeleccionado.Precio,
                Cantidad = 1
            };

            item.PropertyChanged += (_, __) =>
            {
                OnPropertyChanged(nameof(SubtotalGeneral));
                OnPropertyChanged(nameof(Impuesto));
                OnPropertyChanged(nameof(Total));
            };

            Carrito.Add(item);
        }

        OnPropertyChanged(nameof(SubtotalGeneral));
        OnPropertyChanged(nameof(Impuesto));
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    private void QuitarProducto(VentaItem item)
    {
        if (item is null) return;

        Carrito.Remove(item);
        OnPropertyChanged(nameof(SubtotalGeneral));
        OnPropertyChanged(nameof(Impuesto));
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    private void FinalizarVenta()
    {
        if (ClienteSeleccionado is null || Carrito.Count == 0)
            return;

        var venta = new Venta
        {
            NumeroFactura = $"F-{DateTime.Now:yyyyMMddHHmmss}",
            Fecha = DateTime.Now,
            Cliente = ClienteSeleccionado,
            Items = Carrito.ToList(),
            Impuesto = Impuesto
        };

        _ventaRepository.Add(venta);

        _mainViewModel.CurrentViewModel = new ConfVentaViewModel(venta, _mainViewModel);
    }
}