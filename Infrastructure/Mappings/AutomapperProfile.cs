using AutoMapper;
using Core.DTOs;
using Core.Entities;

namespace Infrastructure.Mappings
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            CreateMap<Usuario, UsuarioDto>().ReverseMap();                    
            CreateMap<Op360GuardarOrden, Op360GuardarOrdenDto>().ReverseMap();

            //clave: aaaaORDENESa65sd4f65sdf _01c
            CreateMap<Aire_Scr_OrdenConGeorreferencia, Aire_Scr_OrdenListaDto>().ReverseMap();            
        }
    }
}
