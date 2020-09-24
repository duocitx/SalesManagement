using Journal.Entities;
using Journal.Mappers.Converters;
using Journal.Models;
using Vouchers;
using ProfileMapper = AutoMapper.Profile;

namespace Journal.Mappers
{
    public class JournalBookProfile : ProfileMapper
    {
        public JournalBookProfile()
        {
            CreateMap<string, PersonModel>().ConvertUsing<PersonModelConverter>();
            CreateMap<PersonModel, string>().ConvertUsing<PersonModelConverter>();

            CreateMap<JournalBook, JournalBookModel>()
                .ForMember(x => x.Person, opt => opt.MapFrom(src => src.PersonCode))
                .ForMember(x => x.VoucherType, opt => opt.MapFrom(src => (int)src.VoucherType));
            CreateMap<JournalBookModel, JournalBook>()
                .ForMember(dest => dest.PersonCode, opt => opt.MapFrom(src => src.Person))
                .ForMember(x => x.VoucherType, opt => opt.MapFrom(src => (VoucherType)src.VoucherType));
        }
    }
}
