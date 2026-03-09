using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly List<Usuario> _usuarios = new()
    {
        new Usuario
        {
            Correo = "admin@gmail.com",
            UserName = "admin",
            Password = "1234"
        }
    };

    public bool Login(string userName, string password)
    {
        return _usuarios.Any(u => u.UserName == userName && u.Password == password);
    }

    public bool ExisteUsuario(string userName)
    {
        return _usuarios.Any(u => u.UserName == userName);
    }

    public void Registrar(Usuario usuario)
    {
        _usuarios.Add(usuario);
    }
}