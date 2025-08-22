using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IAuth
    {
        ML.Result Login(string correo, string contraseña);
    }
}
