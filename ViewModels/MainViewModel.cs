using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IProductoRepository _productoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IVentaRepository _ventaRepository;
    private readonly IConfiguracionRepository _configuracionRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    [ObservableProperty]
    private object? currentViewModel;

    public MainViewModel()
    {
        _productoRepository = new ProductoRepository();
        _clienteRepository = new ClienteRepository();
        _ventaRepository = new VentaRepository();
        _configuracionRepository = new ConfiguracionRepository();
        _usuarioRepository = new UsuarioRepository();

        CurrentViewModel = new UserLoginViewModel(_usuarioRepository, this);
    }

    [RelayCommand]
    private void MostrarLogin()
    {
        CurrentViewModel = new UserLoginViewModel(_usuarioRepository, this);
    }

    [RelayCommand]
    private void MostrarSignUp()
    {
        CurrentViewModel = new UserForSignUpViewModel(_usuarioRepository, this);
    }

    [RelayCommand]
    private void MostrarGestionProductos()
    {
        CurrentViewModel = new GestionProViewModel(_productoRepository);
    }

    [RelayCommand]
    private void MostrarNuevaVenta()
    {
        CurrentViewModel = new NuevaVentaViewModel(_productoRepository, _clienteRepository, _ventaRepository, _configuracionRepository, this);
    }

    [RelayCommand]
    private void MostrarConfiguracion()
    {
        CurrentViewModel = new ConfiguracionViewModel(_configuracionRepository);
    }

    [RelayCommand]
    private void MostrarHistorial()
    {
        CurrentViewModel = new HistorialVentasViewModel(_ventaRepository, _clienteRepository);
    }

    [RelayCommand]
    private void MostrarMasVendidos()
    {
        CurrentViewModel = new ProdMasVendidosViewModel(_ventaRepository);
    }

    [RelayCommand]
    private void MostrarConfirmacionVenta()
    {
        CurrentViewModel = new ConfVentaViewModel();
    }
}