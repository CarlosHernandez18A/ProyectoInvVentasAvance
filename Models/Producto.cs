using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Inv_Ventas_Pro.Models;

public partial class Producto : ObservableObject
{
    [ObservableProperty]
    private string codigo = string.Empty;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private string categoria = string.Empty;

    [ObservableProperty]
    private decimal precio;

    [ObservableProperty]
    private int stock;

    [ObservableProperty]
    private bool activo;
}