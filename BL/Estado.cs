using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;

namespace BL
{
    public class Estado : IEstado
    {
        private readonly LoginContext _context;

        public Estado(LoginContext context)
        {
            _context = context;
        }

        public ML.Result EstadoGetAll()
        {
            ML.Result result = new ML.Result();
            try
            {

                var listaEstado = (from estado in _context.Estados
                                select estado).ToList();

                if (listaEstado != null)
                {
                    result.Objects = new List<object>();

                    foreach (var registroEstado in listaEstado)
                    {
                        ML.Estado estado = new ML.Estado();
                        estado.IdEstado = registroEstado.IdEstado;
                        estado.Nombre = registroEstado.Nombre;

                        result.Objects.Add(estado);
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
    }
}
