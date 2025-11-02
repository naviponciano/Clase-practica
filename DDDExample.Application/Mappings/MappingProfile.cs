using AutoMapper;
using DDDExample.Domain.Entities;
using DDDExample.Application.DTOs;

namespace DDDExample.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapeo de la entidad Product al DTO ProductDto
            CreateMap<Product, ProductDto>();

            // Mapeo inverso (opcional)
            CreateMap<ProductDto, Product>();
        }
    }
}