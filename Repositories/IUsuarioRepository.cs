using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inv_Ventas_Pro.Models;

namespace Inv_Ventas_Pro.Repositories;

public interface IUsuarioRepository
{
    bool Login(string userName, string password);
    bool ExisteUsuario(string userName);
    void Registrar(Usuario usuario);
}