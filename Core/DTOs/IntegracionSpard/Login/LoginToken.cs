using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios.Login
{
    public class LoginToken
    {
        public string Id { get; set; }
        public string Usuario { get; set; }
        public string Id_empresa { get; set; }
        public string Rol { get; set; }
        public string Estado { get; set; }
        public string Estado_Proceso { get; set; }
        public string Identificacion { get; set; }
        public string Ciudad { get; set; }
    }
}
