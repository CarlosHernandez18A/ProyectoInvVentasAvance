using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Models;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class ConfiguracionViewModel : ObservableObject
{
    private readonly IConfiguracionRepository _configRepository;

    [ObservableProperty]
    private bool alertasStockBajo;

    [ObservableProperty]
    private bool confirmarEliminacion;

    [ObservableProperty]
    private bool inicioAutomatico;

    [ObservableProperty]
    private decimal impuesto;

    public decimal ImpuestoPreview => 100m * (Impuesto / 100m);
    public decimal TotalPreview => 100m + ImpuestoPreview;

    public ConfiguracionViewModel(IConfiguracionRepository configRepository)
    {
        _configRepository = configRepository;
        Cargar();
    }

    partial void OnImpuestoChanged(decimal value)
    {
        OnPropertyChanged(nameof(ImpuestoPreview));
        OnPropertyChanged(nameof(TotalPreview));
    }

    private void Cargar()
    {
        var config = _configRepository.GetConfiguracion();
        AlertasStockBajo = config.AlertasStockBajo;
        ConfirmarEliminacion = config.ConfirmarEliminacion;
        InicioAutomatico = config.InicioAutomatico;
        Impuesto = config.Impuesto;
    }

    [RelayCommand]
    private void Restablecer()
    {
        AlertasStockBajo = true;
        ConfirmarEliminacion = true;
        InicioAutomatico = false;
        Impuesto = 15;
    }

    [RelayCommand]
    private void GuardarConfiguracion()
    {
        _configRepository.SaveConfiguracion(new ConfiguracionSistema
        {
            AlertasStockBajo = AlertasStockBajo,
            ConfirmarEliminacion = ConfirmarEliminacion,
            InicioAutomatico = InicioAutomatico,
            Impuesto = Impuesto
        });
    }

    [RelayCommand]
    private void Cerrar()
    {
        // Luego puedes usar navegación si quieres cerrar o volver al home
    }
}