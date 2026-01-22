namespace Core.Services
{
    using Core.DTOs;
    using Core.DTOs.AsignarDesasignarOrdenesAGestoresDto;
    using Core.DTOs.CargaInicialGosDto;
    using Core.DTOs.FilesDto;
    using Core.DTOs.Gos.CambiarEstadoOrden;
    using Core.DTOs.Gos.CrearComentario;
    using Core.DTOs.Gos.GetOrdenById;
    using Core.DTOs.Gos.ObtenerArchivosInstancia;
    using Core.DTOs.Gos.ObtenerArchivosInstanciaDetalle;
    using Core.DTOs.Gos.ObtenerOrdenesTrabajoOficinaCentralDto;
    using Core.DTOs.Gos.UpdateOrden;
    using Core.DTOs.Gos.Web.ConsultaOrdenesFechaDto;
    using Core.DTOs.Gos.Web.ConsultarOrdenesGestion;
    using Core.DTOs.Gos.Web.Dashboard;
    using Core.DTOs.Gos.Web.GetSoporteById;
    using Core.DTOs.Gos.Web.UpdateOrden;
    using Core.DTOs.ObtenerOrdenesTrabajoOficinaCentralDto;
    using Core.DTOs.Portal_Funcionarios;
    using Core.DTOs.Portal_Funcionarios.Login;
    using Core.Entities;
    using Core.Enumerations;
    using Core.Exceptions;
    using Core.Interfaces;
    using Core.Options;
    using Core.QueryFilters;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    public class LoginService : ILoginService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileManagementService _fileManagementService;
        private readonly IFileAccessService _fileAccessService;
        private readonly ParametrosOptions _parametrosOptions;

        public LoginService(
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

        public async Task<ResponseDto<RolResponse>> ValidarUsuario( Login usuario)
        {
            Login _login = new Login();
            bool test = await _login.Valida_LDAP(usuario);
            if (test)
            {
                var parametros = new
                {
                    p_usuario_equipo = ("EEP\\" + usuario.usuario_equipo.ToUpper()).Replace("\\", @"\")
                };

                return await _unitOfWork
                    .StoreProcedure<ResponseDto<RolResponse>>()
                    .ExecuteStoreProcedureAsync("SIA.PORTAL_FUNCIONARIOS_EEP.prc_validar_usuario_app", JsonConvert.SerializeObject(parametros));
            }
            else
            {
                return new ResponseDto<RolResponse>
                {
                    Codigo = 1,
                    Mensaje = "Error en validación LDAP",
                    TotalRecords = 0,
                    Datos = new RolResponse { Rol = null }
                };
            }
           
        }

        public async Task<ResponseDto<LoginToken>> DatosToken(decimal cedula)
        {
            var parametros = new
            {
                p_cedula = cedula
            };

            return await _unitOfWork
                       .StoreProcedure<ResponseDto<LoginToken>>()
                       .ExecuteStoreProcedureAsync("SIA.PORTAL_FUNCIONARIOS_EEP.prc_datos_login", JsonConvert.SerializeObject(parametros));

        }

    }
}