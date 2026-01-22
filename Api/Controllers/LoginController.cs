using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System;
using System.Linq;
using Core.Interfaces;
using Core.Services;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Api.Responses;
using Core.DTOs.CargaInicialGosDto;
using Core.DTOs;
using Core.Exceptions;
using Core.DTOs.Portal_Funcionarios;
using System.Threading.Tasks;
using Core.DTOs.Portal_Funcionarios.Login;
using Api.ViewsProcess;
using Microsoft.Extensions.Configuration;

namespace Api.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _LoginService;
        private readonly IConfiguration _configuration;

        public LoginController(ILoginService loginService, IConfiguration configuration)
        {
            _LoginService = loginService;
            _configuration = configuration;
        }

        [HttpPost("Loguear")]
        public async Task<IActionResult> Loguear(Login usuario)
        {
            try
            {
                var resultadoValidacion = await _LoginService.ValidarUsuario(usuario);
                if (resultadoValidacion.Codigo != 0)
                {
                    return Unauthorized(new ApiResponse<LoginToken>(null, resultadoValidacion.Codigo, resultadoValidacion.Mensaje));
                }

                var datosToken = await _LoginService.DatosToken(Convert.ToDecimal(resultadoValidacion.Datos.Cedula));
                if (datosToken.Codigo != 0)
                {
                    return BadRequest(new ApiResponse<LoginToken>(null, datosToken.Codigo, datosToken.Mensaje));
                }

                var tokenProcess = new TokenProcess(_configuration);
                var token = tokenProcess.GenerateToken(datosToken.Datos, HttpContext);
                HttpContext.Response.Headers.Add("Authorization", token);

                return Ok(new ApiResponse<LoginToken>(datosToken.Datos, datosToken.Codigo, datosToken.Mensaje));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>(null, 500, $"Error interno: {ex.Message}"));
            }
        }            
    }
}
