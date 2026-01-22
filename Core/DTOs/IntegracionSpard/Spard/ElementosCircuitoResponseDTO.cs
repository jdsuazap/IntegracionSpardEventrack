using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.IntegracionSpard
{
    public class ElementosCircuitoResponseDTO
    {
        public string CLASEELEMENTO { get; set; }
        public string CODIGOELEMENTO { get; set; }
        public string MATRICULAELEMENTO { get; set; }
        public string POTENCIA { get; set; }
        public string FASES { get; set; }
        public string ESNORMAL_FASEA { get; set; }
        public string ESNORMAL_FASEB { get; set; }
        public string ESNORMAL_FASEC { get; set; }
        public string ESREAL_FASEA { get; set; }
        public string ESREAL_FASEB { get; set; }
        public string ESREAL_FASEC { get; set; }
        public string COORDENADAX { get; set; }
        public string COORDENADAY { get; set; }
        public string CODIGOCIRCUITO { get; set; }
        public string NOMBRECIRCUITO { get; set; }
        public string ESNORMAL_ELEMENTO { get; set; }
        public string ESREAL_ELEMENTO { get; set; }
        public string ES_ELEMENTO { get; set; }
        public string TIPO { get; set; }
        public string FECHAREGISTRO { get; set; }
        public string ISTRANSFORMADO { get; set; }
        public string LATITUD { get; set; }
        public string LONGITUD { get; set; }
        public string ESTADO { get; set; }
    }
}
