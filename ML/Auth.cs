using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Auth
    {
        public int IdAuth { get; set; }
        public string? Correo { get; set; }
        public string? Contraseña { get; set; }
        public string? token { get; set; }
        public Rol? Rol { get; set; }
    }
}
