using TransferMoney.Models;
using Vouchers.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace TransferMoney.Mappers
{
    public class VoucherProfile : ProfileMapper
    {
        public VoucherProfile()
        {
            CreateMap<Voucher, VoucherModel>().ReverseMap();
        }
    }
}
