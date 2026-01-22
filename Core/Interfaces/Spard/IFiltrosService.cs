namespace Core.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Core.Dtos.FiltrosDto;
    using Core.DTOs;
    using Core.DTOs.FilesDto;
    using Core.DTOs.FiltrosDto;
    using Core.DTOs.ObtenerReporteTraza;
    using Core.DTOs.Portal_Funcionarios;
    using Core.DTOs.Portal_Funcionarios.Colaboradores;
    using Core.Entities;
    using Core.Entities.AreaCentralVersion2;
    using Core.QueryFilters;
    using Core.QueryFilters.QueryFiltersSCRWeb;

    public interface IFiltrosService
    {

        Task<ResponseDto<NombresFiltrosResponse>> GetNombresFiltros();
       
    }
}