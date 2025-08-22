using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;

namespace BL
{
    public class Colonia : IColonia
    {
        private readonly LoginContext _context;

        public Colonia(LoginContext context)
        {
            _context = context;
        }

        public ML.Result ColoniaGetAll(int IdMunicipio)
        {
            ML.Result result = new ML.Result();
            try
            {

                var listaColonia = (from coloinia in _context.Colonia
                                    where coloinia.IdMunicipio == IdMunicipio
                                   select coloinia).ToList();

                if (listaColonia != null)
                {
                    result.Objects = new List<object>();

                    foreach (var registroColonia in listaColonia)
                    {
                        ML.Colonia colonia = new ML.Colonia();
                        colonia.IdColonia = registroColonia.IdColonia;
                        colonia.Nombre = registroColonia.Nombre;
                        colonia.CodigoPostal = registroColonia.CodigoPostal;

                        result.Objects.Add(colonia);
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
