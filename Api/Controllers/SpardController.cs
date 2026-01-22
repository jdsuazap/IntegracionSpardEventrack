using Microsoft.AspNetCore.Mvc;
using System;
using Api.Responses;
using Core.DTOs;
using Core.Exceptions;
using System.Threading.Tasks;
using Core.DTOs.IntegracionSpard;
using Core.Interfaces;

namespace Api.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    //[Authorize(Policy = "ShouldBeAnPFAdmin")]
    [ApiController]
    public class SpardController : ControllerBase
    {
        private readonly ISpardService _spardService;


        public SpardController(ISpardService spardService)
        {
            _spardService = spardService;
        }

        //[HttpGet("GetSubestaciones", Name = "GetSubestaciones")]
        //[Consumes("application/json")]
        //public async Task<IActionResult> GetSubestaciones()
        //{
        //    try
        //    {
        //        var data = await _spardService.GetSubestaciones();
        //        var statusCode = data.Codigo == 0 ? 200 : 400;
        //        var response = new ApiResponse<ResponseDto<ListadoSwitchesResponseDTO>>(data, statusCode, data.Datos.Switches.Count);

        //        return statusCode == 200 ? Ok(response) : BadRequest(response);
        //    }
        //    catch (Exception e)
        //    {
        //        throw new BusinessException($"Error: {e.Message}, {e.InnerException?.Message ?? ""}");
        //    }
        //}

        [HttpGet("GetTramosBJCircuitos", Name = "GetTramosBJCircuitos")]
        [Consumes("application/json")]
        public async Task<IActionResult> GetTramosBJCircuitos()
        {
            try
            {
                var data = await _spardService.GetTramosBJCircuitos();
                var statusCode = data.Codigo == 0 ? 200 : 400;
                var response = new ApiResponse<ResponseDto<ListadoElementosCircuitoResponseDTO>>(data, statusCode, data.Datos.Switches.Count);

                return statusCode == 200 ? Ok(response) : BadRequest(response);
            }
            catch (Exception e)
            {
                throw new BusinessException($"Error: {e.Message}, {e.InnerException?.Message ?? ""}");
            }
        }

        [HttpGet("GetTransformadoresCircuitos", Name = "GetTransformadoresCircuitos")]
        [Consumes("application/json")]
        public async Task<IActionResult> GetTransformadoresCircuitos()
        {
            try
            {
                var data = await _spardService.GetTransformadoresCircuitos();
                var statusCode = data.Codigo == 0 ? 200 : 400;
                var response = new ApiResponse<ResponseDto<ListadoElementosCircuitoResponseDTO>>(data, statusCode, data.Datos.Switches.Count);

                return statusCode == 200 ? Ok(response) : BadRequest(response);
            }
            catch (Exception e)
            {
                throw new BusinessException($"Error: {e.Message}, {e.InnerException?.Message ?? ""}");
            }
        }

        [HttpGet("GetReclosersCircuitos", Name = "GetReclosersCircuitos")]
        [Consumes("application/json")]
        public async Task<IActionResult> GetReclosersCircuitos()
        {
            try
            {
                var data = await _spardService.GetRecloserCircuito();
                var statusCode = data.Codigo == 0 ? 200 : 400;
                var response = new ApiResponse<ResponseDto<ListadoElementosCircuitoResponseDTO>>(data, statusCode, data.Datos.Switches.Count);

                return statusCode == 200 ? Ok(response) : BadRequest(response);
            }
            catch (Exception e)
            {
                throw new BusinessException($"Error: {e.Message}, {e.InnerException?.Message ?? ""}");
            }
        }

        [HttpGet("GetSwitchesCircuitos", Name = "GetSwitchesCircuitos")]
        [Consumes("application/json")]
        public async Task<IActionResult> GetSwitchesCircuitos()
        {
            try
            {
                var data = await _spardService.GetSwitchesCircuito();
                var statusCode = data.Codigo == 0 ? 200 : 400;
                var response = new ApiResponse<ResponseDto<ListadoElementosCircuitoResponseDTO>>(data, statusCode, data.Datos.Switches.Count);

                return statusCode == 200 ? Ok(response) : BadRequest(response);
            }
            catch (Exception e)
            {
                throw new BusinessException($"Error: {e.Message}, {e.InnerException?.Message ?? ""}");
            }
        }
    }
}
