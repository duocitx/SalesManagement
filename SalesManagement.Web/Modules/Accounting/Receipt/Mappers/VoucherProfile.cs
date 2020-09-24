using Receipt.Mappers.Converters;
using Receipt.Models;
using Vouchers.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Receipt.Mappers
{
    public class VoucherProfile : ProfileMapper
    {
        public VoucherProfile()
        {
            CreateMap<string, PersonModel>().ConvertUsing<PersonModelConverter>();
            CreateMap<PersonModel, string>().ConvertUsing<PersonModelConverter>();

            CreateMap<Voucher, VoucherModel>()
                .ForMember(x => x.Person, opt => opt.MapFrom(src => src.PersonCode))
                .ForMember(dest => dest.Details, opt => opt.Ignore());
            CreateMap<VoucherModel, Voucher>()
                .ForMember(dest => dest.PersonCode, opt => opt.MapFrom(src => src.Person));
        }
    }
}
