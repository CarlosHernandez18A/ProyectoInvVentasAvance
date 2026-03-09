
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Inv_Ventas_Pro.Models;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class ProdMasVendidosViewModel : ObservableObject
{
    public ObservableCollection<ProductoMasVendido> ProductosMasVendidos { get; } = new();

    public int TotalGeneralVendidas => ProductosMasVendidos.Sum(x => x.TotalVendidas);

    public ProdMasVendidosViewModel(IVentaRepository ventaRepository)
    {
        foreach (var item in ventaRepository.GetProductosMasVendidos())
            ProductosMasVendidos.Add(item);

        OnPropertyChanged(nameof(TotalGeneralVendidas));
    }
}