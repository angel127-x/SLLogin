using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;

namespace BL
{
    public class Rol : IRol
    {
        private readonly LoginContext _context;

        public Rol(LoginContext context)
        {
            _context = context;
        }

        public ML.Result RolGetAll()
        {
            ML.Result result = new ML.Result();
            try
            {

                var listaRol = (from rol in _context.Rols
                                select rol).ToList();

                if (listaRol != null)
                {
                    result.Objects = new List<object>();

                    foreach (var registroRol in listaRol)
                    {
                        ML.Rol rol = new ML.Rol();
                        rol.IdRol = registroRol.IdRol;
                        rol.NombreRol = registroRol.Rol1;

                        result.Objects.Add(rol);
                    }
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron registros de Rol";
                }
            }
            catch (Exception ex)
            {
                result.Correct= false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }
    }
}
