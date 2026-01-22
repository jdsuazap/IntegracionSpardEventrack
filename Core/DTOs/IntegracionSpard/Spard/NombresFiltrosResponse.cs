using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios.Colaboradores
{
    public class NombresFiltrosResponse
    {
        public List<NombresFiltros> Filtros { get; set; }
    }

    public class NombresFiltros
    {
        public string campo { get; set; }
        public string tabla { get; set; }
    }

}
