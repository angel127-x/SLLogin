using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ML;

namespace BL
{
    public class Usuario : IUsuario
    {
        private readonly LoginContext _context;

        public Usuario(LoginContext context)
        {
            _context = context;
        }

        public ML.Result UsuarioGetAll()
        {
            ML.Result result = new ML.Result();
            try
            {
                var listaUsuario = (from usuario in _context.Usuarios
                                    join auth in _context.Auths on usuario.IdAuth equals auth.IdAuth
                                    join rol in _context.Rols on auth.IdRol equals rol.IdRol
                                    select new
                                    {
                                        usuario.IdUsuario,
                                        usuario.UserName,
                                        usuario.Nombre,
                                        usuario.ApellidoPaterno,
                                        usuario.ApellidoMaterno,
                                        usuario.Telefono,
                                        usuario.Sexo,
                                        usuario.FechaDeNacimiento,
                                        usuario.Imagen,
                                        auth.IdAuth,
                                        rol.IdRol,
                                        nombreRol = rol.Rol1
                                    }).ToList();

                if (listaUsuario != null)
                {
                    result.Objects = new List<object>();
                    foreach (var regitroUsuario in listaUsuario)
                    {
                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Auth = new ML.Auth();
                        usuario.Auth.Rol = new ML.Rol();

                        usuario.IdUsuario = regitroUsuario.IdUsuario;
                        usuario.UserName = regitroUsuario.UserName;
                        usuario.Nombre = regitroUsuario.Nombre;
                        usuario.ApellidoPaterno = regitroUsuario.ApellidoPaterno;
                        usuario.ApellidoMaterno = regitroUsuario.ApellidoMaterno;
                        usuario.Telefono = regitroUsuario.Telefono;
                        usuario.Sexo = regitroUsuario.Sexo;
                        usuario.FechaDeNacimiento = string.Format("{0:yyyy-MM-dd}", regitroUsuario.FechaDeNacimiento);
                        usuario.Auth.IdAuth = regitroUsuario.IdAuth;
                        usuario.Auth.Rol.IdRol = regitroUsuario.IdRol;
                        usuario.Auth.Rol.NombreRol = regitroUsuario.nombreRol;

                        result.Objects.Add(usuario);
                    }

                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron registros";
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
        public ML.Result UsuarioGetById(int IdUsuario)
        {
            ML.Result result = new ML.Result();
            try
            {
                var regitroUsuario = (from usuario in _context.Usuarios
                                      join auth in _context.Auths on usuario.IdAuth equals auth.IdAuth
                                      join rol in _context.Rols on auth.IdRol equals rol.IdRol
                                      where usuario.IdUsuario == IdUsuario
                                      select new
                                      {
                                          usuario.IdUsuario,
                                          usuario.UserName,
                                          usuario.Nombre,
                                          usuario.ApellidoPaterno,
                                          usuario.ApellidoMaterno,
                                          usuario.Telefono,
                                          usuario.Sexo,
                                          usuario.FechaDeNacimiento,
                                          usuario.Imagen,
                                          auth.IdAuth,
                                          rol.IdRol,
                                          nombreRol = rol.Rol1
                                      }).SingleOrDefault();

                if (regitroUsuario != null)
                {

                    ML.Usuario usuario = new ML.Usuario();
                    usuario.Auth = new ML.Auth();
                    usuario.Auth.Rol = new ML.Rol();

                    usuario.IdUsuario = regitroUsuario.IdUsuario;
                    usuario.UserName = regitroUsuario.UserName;
                    usuario.Nombre = regitroUsuario.Nombre;
                    usuario.ApellidoPaterno = regitroUsuario.ApellidoPaterno;
                    usuario.ApellidoMaterno = regitroUsuario.ApellidoMaterno;
                    usuario.Telefono = regitroUsuario.Telefono;
                    usuario.Sexo = regitroUsuario.Sexo;
                    usuario.FechaDeNacimiento = string.Format("{0:yyyy-MM-dd}", regitroUsuario.FechaDeNacimiento);
                    usuario.Auth.IdAuth = regitroUsuario.IdAuth;
                    usuario.Auth.Rol.IdRol = regitroUsuario.IdRol;
                    usuario.Auth.Rol.NombreRol = regitroUsuario.nombreRol;

                    result.Object = usuario;


                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron registros";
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
        public ML.Result UsuarioAdd(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            var img = usuario.Imagen == null ? [0] : usuario.Imagen;

            try
            {

                int filasAfectadas = _context.Database.ExecuteSqlRaw(
    "EXEC UsuarioAdd @Correo, @Contraseña, @IdRol, @UserName, @Nombre, @ApellidoPaterno, @ApellidoMaterno, @Telefono, @Sexo, @FechaNacimiento, @Img, @Calle, @NumInt, @NumExt, @IdColonia",
    new[]
    {
        new SqlParameter("@Correo", usuario.Auth.Correo),
        new SqlParameter("@Contraseña", usuario.Auth.Contraseña),
        new SqlParameter("@IdRol", usuario.Auth.Rol.IdRol),
        new SqlParameter("@UserName", usuario.UserName),
        new SqlParameter("@Nombre", usuario.Nombre),
        new SqlParameter("@ApellidoPaterno", usuario.ApellidoPaterno),
        new SqlParameter("@ApellidoMaterno", usuario.ApellidoMaterno),
        new SqlParameter("@Telefono", usuario.Telefono),
        new SqlParameter("@Sexo", usuario.Sexo),
        new SqlParameter("@FechaNacimiento", usuario.FechaDeNacimiento),
        new SqlParameter("@Img", img),
        new SqlParameter("@Calle", usuario.Direccion.Calle),
        new SqlParameter("@NumInt", usuario.Direccion.NumeroInterior),
        new SqlParameter("@NumExt", usuario.Direccion.NumeroExterior),
        new SqlParameter("@IdColonia", usuario.Direccion.Colonia.IdColonia),
    });

                if (filasAfectadas > 0)
                {
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Hubo un error al agregar el registro";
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

        public ML.Result UsuarioUpdate(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {

                var img = usuario.Imagen == null ? [0] : usuario.Imagen;

                int filasAfectadas = _context.Database.ExecuteSqlRaw(
    "EXEC UsuarioUpdate @IdAuth, @Correo, @Contraseña, @IdRol, @IdUsuario, @UserName, @Nombre, @ApellidoPaterno, @ApellidoMaterno, @Telefono, @Sexo, @FechaNacimiento, @Imagen, @Calle, @NumeroInterior, @NumeroExterior, @IdColonia",
    new[]
    {
        new SqlParameter("@IdAuth", usuario.Auth.IdAuth),
        new SqlParameter("@Correo", usuario.Auth.Correo),
        new SqlParameter("@Contraseña", usuario.Auth.Contraseña),
        new SqlParameter("@IdRol", usuario.Auth.Rol.IdRol),

        new SqlParameter("@IdUsuario", usuario.IdUsuario),
        new SqlParameter("@UserName", usuario.UserName),
        new SqlParameter("@Nombre", usuario.Nombre),
        new SqlParameter("@ApellidoPaterno", usuario.ApellidoPaterno),
        new SqlParameter("@ApellidoMaterno", usuario.ApellidoMaterno),
        new SqlParameter("@Telefono", usuario.Telefono),
        new SqlParameter("@Sexo", usuario.Sexo),
        new SqlParameter("@FechaNacimiento", usuario.FechaDeNacimiento),
        new SqlParameter("@Imagen", img),

        new SqlParameter("@Calle", usuario.Direccion.Calle),
        new SqlParameter("@NumeroInterior", usuario.Direccion.NumeroInterior),
        new SqlParameter("@NumeroExterior", usuario.Direccion.NumeroExterior),
        new SqlParameter("@IdColonia", usuario.Direccion.Colonia.IdColonia),
    });
                if (filasAfectadas > 0)
                {
                    result.Correct = true;
                }else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Hubo un error al actualizar el producto";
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
