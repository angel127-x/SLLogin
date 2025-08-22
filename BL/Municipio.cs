using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;

namespace BL
{
    public class Municipio : IMunicipio
    {
        private readonly LoginContext _context;

        public Municipio(LoginContext context)
        {
            _context = context;
        }

        public ML.Result MunicipioGetAll(int IdEstado)
        {
            ML.Result result = new ML.Result();
            try
            {

                var listaMunicipio = (from municipio in _context.Municipios
                                      where municipio.IdEstado == IdEstado
                                   select municipio).ToList();

                if (listaMunicipio != null)
                {
                    result.Objects = new List<object>();

                    foreach (var registroEstado in listaMunicipio)
                    {
                        ML.Municipio municipio = new ML.Municipio();
                        municipio.IdMunicipio = registroEstado.IdMunicipio;
                        municipio.Nombre = registroEstado.Nombre;

                        result.Objects.Add(municipio);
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
