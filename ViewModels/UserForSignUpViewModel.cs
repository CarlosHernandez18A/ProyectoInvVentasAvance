
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inv_Ventas_Pro.Models;
using Inv_Ventas_Pro.Repositories;

namespace Inv_Ventas_Pro.ViewModels;

public partial class UserForSignUpViewModel : ObservableObject
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private string correo = string.Empty;

    [ObservableProperty]
    private string userName = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    public UserForSignUpViewModel(IUsuarioRepository usuarioRepository, MainViewModel mainViewModel)
    {
        _usuarioRepository = usuarioRepository;
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    private void SignUp()
    {
        if (string.IsNullOrWhiteSpace(Correo) ||
            string.IsNullOrWhiteSpace(UserName) ||
            string.IsNullOrWhiteSpace(Password))
            return;

        if (Password != ConfirmPassword)
            return;

        if (_usuarioRepository.ExisteUsuario(UserName))
            return;

        _usuarioRepository.Registrar(new Usuario
        {
            Correo = Correo,
            UserName = UserName,
            Password = Password
        });

        _mainViewModel.MostrarLoginCommand.Execute(null);
    }

    [RelayCommand]
    private void Cancelar()
    {
        _mainViewModel.MostrarLoginCommand.Execute(null);
    }
}