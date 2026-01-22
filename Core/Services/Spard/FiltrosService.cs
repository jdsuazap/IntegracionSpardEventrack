using Core.DTOs;
using Core.DTOs.FiltrosDto;
using Core.DTOs.Portal_Funcionarios;
using Core.DTOs.Portal_Funcionarios.Colaboradores;
using Core.Interfaces;
using Core.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Core.Services
{
    public class FiltrosService : IFiltrosService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileManagementService _fileManagementService;
        private readonly IFileAccessService _fileAccessService;
        private readonly ParametrosOptions _parametrosOptions;

        public FiltrosService(
            IUnitOfWork unitOfWork, 
            IFileManagementService fileManagementService, 
            IFileAccessService fileAccessService,
            IOptions<ParametrosOptions> parametrosOptions)
        {
            _unitOfWork = unitOfWork;
            _fileManagementService = fileManagementService;
            _fileAccessService = fileAccessService;
            _parametrosOptions = parametrosOptions.Value;
        }

        public async Task<ResponseDto<NombresFiltrosResponse>> GetNombresFiltros()
        {
            return await _unitOfWork.StoreProcedure<ResponseDto<NombresFiltrosResponse>>().ExecuteStoreProcedureAsync("SIA.PORTAL_FUNCIONARIOS_EEP.prc_obtener_campos_filtro");
        }
    }
}