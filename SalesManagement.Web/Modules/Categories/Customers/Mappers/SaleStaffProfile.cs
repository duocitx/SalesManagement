using AutoMapper;
using Customers.Models;
using People.Entities;

namespace Customers.Mappers
{
    public class SaleStaffProfile : Profile
    {
        public SaleStaffProfile()
        {
            CreateMap<Person, SaleStaffModel>();
            CreateMap<SaleStaffModel, Person>();
        }
    }
}
