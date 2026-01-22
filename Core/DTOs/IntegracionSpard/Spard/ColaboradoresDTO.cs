using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios
{
    public class ColaboradoresDTO
    {
        public decimal ID { get; set; }
        public string IDENTIFICACION { get; set; }
        public string NOMBRES { get; set; }
        public string APELLIDOS { get; set; }
        public string TELEFONO_CELULAR { get; set; }
        public string SEDE { get; set; }
        public string EMPRESA { get; set; }
        public string GERENCIA { get; set; }
        public string CORREO_CORPORATIVO { get; set; }
        public string CARGO { get; set; }
        public string ESTADO { get; set; }
        public string ESTADO_PROCESO { get; set; }
    }
}
