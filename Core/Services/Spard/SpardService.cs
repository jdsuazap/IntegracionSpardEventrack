using Core.DTOs;
using Core.Interfaces;
using Core.Options;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Core.DTOs.IntegracionSpard;
using Core.Interfaces.Spard;

namespace Core.Services
{
    public class SpardService : ISpardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileManagementService _fileManagementService;
        private readonly IFileAccessService _fileAccessService;
        private readonly IOracleSiaRepository _pardService;
        private readonly ParametrosOptions _parametrosOptions;

        public SpardService(
            IUnitOfWork unitOfWork, 
            IOracleSiaRepository pardService,
            IFileManagementService fileManagementService, 
            IFileAccessService fileAccessService,
            IOptions<ParametrosOptions> parametrosOptions)
        {
            _unitOfWork = unitOfWork;
            _pardService = pardService;
            _fileManagementService = fileManagementService;
            _fileAccessService = fileAccessService;
            _parametrosOptions = parametrosOptions.Value;
        }

        public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTramosBJCircuitos()
        {
            return await _pardService.GetTramosBJCircuitos();
        } 
        
        public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTransformadoresCircuitos()
        {
            return await _pardService.GetTransformadoresCircuitos();
        }

        public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetRecloserCircuito()
        {
            return await _pardService.GetRecloserCircuito();
        } 

        public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetSwitchesCircuito()
        {
            return await _pardService.GetSwitchesCircuito();
        }
    }
}