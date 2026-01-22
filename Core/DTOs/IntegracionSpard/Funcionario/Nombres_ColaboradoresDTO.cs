using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios.Funcionario
{
    public class Nombres_ColaboradoresDTO
    {
        public List<Nombres_DTO> Nombres_Colaboradores { get; set; }
    }

    public class Nombres_DTO    
    {
        public string NOMBRES { get; set; }
    }
}
