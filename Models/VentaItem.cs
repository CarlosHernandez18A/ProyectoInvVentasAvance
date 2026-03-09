using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Inv_Ventas_Pro.Models;

public partial class VentaItem : ObservableObject
{
    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private decimal precio;

    [ObservableProperty]
    private int cantidad = 1;

    public decimal Subtotal => Precio * Cantidad;

    partial void OnCantidadChanged(int value)
    {
        OnPropertyChanged(nameof(Subtotal));
    }
}