namespace Core.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Core.Dtos.FiltrosDto;
    using Core.DTOs;
    using Core.DTOs.FilesDto;
    using Core.DTOs.FiltrosDto;
    using Core.DTOs.ObtenerReporteTraza;
    using Core.DTOs.Portal_Funcionarios.Colaboradores;
    using Core.Entities;
    using Core.Entities.AreaCentralVersion2;
    using Core.QueryFilters;
    using Core.QueryFilters.QueryFiltersSCRWeb;
    using Core.DTOs.IntegracionSpard;

    public interface ISpardService
    {
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTramosBJCircuitos();
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTransformadoresCircuitos();
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetRecloserCircuito();
        Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetSwitchesCircuito();
    }
}