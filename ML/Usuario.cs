using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string? UserName { get; set; }
        public string? Nombre { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public string? Telefono { get; set; }
        public string? Sexo { get; set; }
        public string? FechaDeNacimiento { get; set; }
        public byte[]? Imagen { get; set; }
        public Auth? Auth { get; set; }
        public Direccion? Direccion { get; set; }
        
    }
}
