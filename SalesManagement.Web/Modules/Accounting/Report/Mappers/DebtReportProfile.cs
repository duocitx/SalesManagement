using Report.Mappers.Converters;
using Report.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Report.Mappers
{
    public class DebtReportProfile : ProfileMapper
    {
        public DebtReportProfile()
        {
            CreateMap<string, PersonModel>().ConvertUsing<PersonModelConverter>();
            CreateMap<PersonModel, string>().ConvertUsing<PersonModelConverter>();
        }
    }
}
