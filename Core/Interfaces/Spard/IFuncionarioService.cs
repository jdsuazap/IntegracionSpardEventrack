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
    using Core.DTOs.Portal_Funcionarios.Funcionario;
    using Core.Entities;
    using Core.Entities.AreaCentralVersion2;
    using Core.QueryFilters;
    using Core.QueryFilters.QueryFiltersSCRWeb;

    public interface IFuncionarioService
    {
        Task<ResponseDto<Nombres_ColaboradoresDTO>> NombresColaboradores();
        Task<ResponseDto<ColaboradoresDTO>> ObtenerColaborador(ObtenerColaboradorDTO param);
    }
}