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
using Core.DTOs.Portal_Funcionarios.Funcionario;

namespace Core.Services
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileManagementService _fileManagementService;
        private readonly IFileAccessService _fileAccessService;
        private readonly ParametrosOptions _parametrosOptions;

        public FuncionarioService(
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

        public async Task<ResponseDto<Nombres_ColaboradoresDTO>> NombresColaboradores()
        {
            return await _unitOfWork.StoreProcedure<ResponseDto<Nombres_ColaboradoresDTO>>().ExecuteStoreProcedureAsync("SIA.PORTAL_FUNCIONARIOS_EEP.prf_nombres_colaboradores");
        }

        public async Task<ResponseDto<ColaboradoresDTO>> ObtenerColaborador(ObtenerColaboradorDTO param)
        {
            var payload = new
            {
                cedula = param.cedula,
                nombre = param.nombre,
                guia = param.guia
            };

            string jsonInput = JsonConvert.SerializeObject(payload);

            return await _unitOfWork.StoreProcedure<ResponseDto<ColaboradoresDTO>>().ExecuteStoreProcedureAsync("SIA.PORTAL_FUNCIONARIOS_EEP.prf_consultar_info_colaborador", jsonInput);
        }
    }
}