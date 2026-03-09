
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Inv_Ventas_Pro.Models;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class HistorialVentasViewModel : ObservableObject
{
    private readonly IVentaRepository _ventaRepository;

    public ObservableCollection<Cliente> Clientes { get; } = new();
    public ObservableCollection<Venta> VentasFiltradas { get; } = new();

    [ObservableProperty]
    private DateTime? fechaInicio;

    [ObservableProperty]
    private Cliente? clienteSeleccionado;

    public HistorialVentasViewModel(IVentaRepository ventaRepository, IClienteRepository clienteRepository)
    {
        _ventaRepository = ventaRepository;

        Clientes.Add(new Cliente { Id = 0, Nombre = "Todos" });

        foreach (var c in clienteRepository.GetAll())
            Clientes.Add(c);

        ClienteSeleccionado = Clientes.FirstOrDefault();
        FechaInicio = DateTime.Today.AddMonths(-1);

        AplicarFiltros();
    }

    partial void OnFechaInicioChanged(DateTime? value) => AplicarFiltros();
    partial void OnClienteSeleccionadoChanged(Cliente? value) => AplicarFiltros();

    private void AplicarFiltros()
    {
        VentasFiltradas.Clear();

        var ventas = _ventaRepository.GetAll().AsEnumerable();

        if (FechaInicio.HasValue)
            ventas = ventas.Where(v => v.Fecha.Date >= FechaInicio.Value.Date);

        if (ClienteSeleccionado is not null && ClienteSeleccionado.Id != 0)
            ventas = ventas.Where(v => v.Cliente.Id == ClienteSeleccionado.Id);

        foreach (var venta in ventas)
            VentasFiltradas.Add(venta);
    }
}