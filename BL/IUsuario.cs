using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IUsuario
    {
        public ML.Result UsuarioGetAll();

        public ML.Result UsuarioGetById(int IdUsuario);

        public ML.Result UsuarioAdd(ML.Usuario usuario);
        public ML.Result UsuarioUpdate(ML.Usuario usuario);
    }
}
