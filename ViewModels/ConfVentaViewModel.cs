using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.ViewModels;

public partial class ConfVentaViewModel : ObservableObject
{
    private readonly MainViewModel? _mainViewModel;

    public ObservableCollection<VentaItem> Carrito { get; } = new();

    [ObservableProperty]
    private Cliente cliente = new();

    [ObservableProperty]
    private string fechaVenta = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

    [ObservableProperty]
    private decimal subtotalGeneral;

    [ObservableProperty]
    private decimal impuesto;

    [ObservableProperty]
    private decimal total;

    public ConfVentaViewModel()
    {
    }

    public ConfVentaViewModel(Venta venta, MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;

        Cliente = venta.Cliente;
        FechaVenta = venta.Fecha.ToString("dd/MM/yyyy HH:mm");
        SubtotalGeneral = venta.Subtotal;
        Impuesto = venta.Impuesto;
        Total = venta.Total;

        foreach (var item in venta.Items)
            Carrito.Add(item);
    }

    [RelayCommand]
    private void CancelarVenta()
    {
        _mainViewModel?.MostrarNuevaVentaCommand.Execute(null);
    }

    [RelayCommand]
    private void ConfirmarVenta()
    {
        
    }

    [RelayCommand]
    private void GenerarTicket()
    {

    }
}