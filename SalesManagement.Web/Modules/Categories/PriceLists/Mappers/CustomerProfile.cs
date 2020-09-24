using AutoMapper;
using People.Entities;
using PriceLists.Models;

namespace PriceLists.Mappers
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Person, CustomerModel>().ReverseMap();
        }
    }
}
