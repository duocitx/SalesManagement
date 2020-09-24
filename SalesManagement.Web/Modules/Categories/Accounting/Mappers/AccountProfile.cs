using Accounting.Entities;
using Accounting.Models;
using AutoMapper;

namespace Accounting.Mappers
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<Account, AccountModel>()
                .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.WarehouseCode));
            CreateMap<AccountModel, Account>()
                .ForMember(dest => dest.WarehouseCode, opt => opt.MapFrom(src => src.Warehouse));
        }
    }
}
