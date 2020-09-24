using Payment.Models;
using Vouchers.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Payment.Mappers
{
    public class VoucherItemProfile : ProfileMapper
    {
        public VoucherItemProfile()
        {
            CreateMap<VoucherItem, VoucherItemModel>()
                .ForMember(dest => dest.Invoice, opt => opt.MapFrom(src => src.ProductCode))
                .ForMember(dest => dest.Payment, opt => opt.Ignore());
            CreateMap<VoucherItemModel, VoucherItem>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Invoice));
        }
    }
}
