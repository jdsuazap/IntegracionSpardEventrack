using Core.DTOs.IntegracionSpard;
using Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.Spard
{
    public interface IOracleSiaRepository
    {
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTramosBJCircuitos();
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTransformadoresCircuitos();
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetRecloserCircuito();
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetSwitchesCircuito();

    }
}
