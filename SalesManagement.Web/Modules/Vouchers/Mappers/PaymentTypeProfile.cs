using Vouchers.Mappers.Converters;
using ProfileMapper = AutoMapper.Profile;

namespace Vouchers.Mappers
{
    public class PaymentTypeProfile : ProfileMapper
    {
        public PaymentTypeProfile()
        {
            CreateMap<PaymentType, string>().ConvertUsing<PaymentTypeConverter>();
        }
    }
}
