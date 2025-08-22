using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;

namespace BL
{
    public class Auth : IAuth
    {
        private readonly LoginContext _context;

        public Auth(LoginContext context)
        {
            _context = context;
        }

        public ML.Result Login(string correo, string contraseña)
        {
            ML.Result result = new ML.Result();

            try
            {
                var registroAuth = (from usuario in _context.Usuarios
                                    join auth in _context.Auths on usuario.IdAuth equals auth.IdAuth
                                    join rol in _context.Rols on auth.IdRol equals rol.IdRol
                                    where auth.Correo == correo & auth.Contraseña == contraseña
                                    select new
                                    {
                                        usuario.IdUsuario,
                                        usuario.Nombre,
                                        usuario.ApellidoPaterno,
                                        usuario.ApellidoMaterno,
                                        auth.IdAuth,
                                        rol.IdRol,
                                        nombreRol = rol.Rol1
                                    }).SingleOrDefault();

                if (registroAuth != null)
                {
                    ML.Usuario usuario = new ML.Usuario();
                    usuario.Auth = new ML.Auth();
                    usuario.Auth.Rol = new ML.Rol();

                    usuario.Nombre = registroAuth.Nombre;
                    usuario.Auth.Correo = correo;
                    usuario.Auth.Contraseña = contraseña;
                    usuario.Auth.Rol.NombreRol = registroAuth.nombreRol;

                    result.Object = usuario;

                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Error de inicio de sesion";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }
    }
}
