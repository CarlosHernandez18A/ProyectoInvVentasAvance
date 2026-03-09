using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class UserLoginViewModel : ObservableObject
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private string userName = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    public UserLoginViewModel(IUsuarioRepository usuarioRepository, MainViewModel mainViewModel)
    {
        _usuarioRepository = usuarioRepository;
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    private void Login()
    {
        if (_usuarioRepository.Login(UserName, Password))
        {
            _mainViewModel.MostrarGestionProductosCommand.Execute(null);
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        UserName = string.Empty;
        Password = string.Empty;
    }

    [RelayCommand]
    private void IrRegistro()
    {
        _mainViewModel.MostrarSignUpCommand.Execute(null);
    }
}