using AutoMapper;
using Translate.Entities;
using Translate.Models.ViewModels;

namespace Translate.Mappers
{
    public class ResourceProfile : Profile
    {
        public ResourceProfile()
        {
            CreateMap<Resource, ResourceViewModel>().ReverseMap();
        }
    }
}
