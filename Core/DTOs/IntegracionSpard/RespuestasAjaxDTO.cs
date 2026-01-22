using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios
{
    public class RespuestasAjaxDTO
    {
        public bool Res { get; set; }
        public string Msj { get; set; }

        public RespuestasAjaxDTO(bool res, string msj)
        {
            Res = res;
            Msj = msj;
        }
    }
}
