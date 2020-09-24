using Receipt.Models;
using Vouchers.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Receipt.Mappers
{
    public class VoucherItemProfile : ProfileMapper
    {
        public VoucherItemProfile()
        {
            CreateMap<VoucherItem, VoucherItemModel>()
                .ForMember(dest => dest.Invoice, opt => opt.MapFrom(src => src.ProductCode));
            CreateMap<VoucherItemModel, VoucherItem>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Invoice));
        }
    }
}
