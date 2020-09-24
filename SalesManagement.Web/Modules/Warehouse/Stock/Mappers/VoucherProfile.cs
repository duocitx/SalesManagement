using Stock.Mappers.Converters;
using Stock.Models;
using Vouchers.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Stock.Mappers
{
    public class VoucherProfile : ProfileMapper
    {
        public VoucherProfile()
        {
            CreateMap<string, PersonModel>().ConvertUsing<PersonModelConverter>();
            CreateMap<PersonModel, string>().ConvertUsing<PersonModelConverter>();

            CreateMap<Voucher, VoucherImportModel>()
                .ForMember(x => x.Person, opt => opt.MapFrom(src => src.PersonCode))
                .ForMember(x => x.Warehouse, opt => opt.MapFrom(src => src.WarehouseCode))
                .ForMember(dest => dest.Details, opt => opt.Ignore())
                .ForMember(dest => dest.AllowModify, opt => opt.Ignore())
                .ForMember(dest => dest.Payed, opt => opt.Ignore());
            CreateMap<VoucherImportModel, Voucher>()
                .ForMember(dest => dest.PersonCode, opt => opt.MapFrom(src => src.Person))
                .ForMember(dest => dest.WarehouseCode, opt => opt.MapFrom(src => src.Warehouse));

            CreateMap<Voucher, VoucherExportModel>()
                .ForMember(x => x.Person, opt => opt.MapFrom(src => src.PersonCode))
                .ForMember(x => x.Staff, opt => opt.MapFrom(src => src.StaffCode))
                .ForMember(x => x.Warehouse, opt => opt.MapFrom(src => src.WarehouseCode))
                .ForMember(dest => dest.Details, opt => opt.Ignore())
                .ForMember(dest => dest.AllowModify, opt => opt.Ignore())
                .ForMember(dest => dest.Payed, opt => opt.Ignore());
            CreateMap<VoucherExportModel, Voucher>()
                .ForMember(dest => dest.PersonCode, opt => opt.MapFrom(src => src.Person))
                .ForMember(dest => dest.StaffCode, opt => opt.MapFrom(src => src.Staff))
                .ForMember(dest => dest.WarehouseCode, opt => opt.MapFrom(src => src.Warehouse));

            CreateMap<Voucher, VoucherTransferModel>()
                .ForMember(x => x.FromWarehouse, opt => opt.MapFrom(src => src.WarehouseCode))
                .ForMember(x => x.ToWarehouse, opt => opt.MapFrom(src => src.WarehouseCode2))
                .ForMember(dest => dest.Details, opt => opt.Ignore())
                .ForMember(dest => dest.AllowModify, opt => opt.Ignore());
            CreateMap<VoucherTransferModel, Voucher>()
                .ForMember(dest => dest.WarehouseCode, opt => opt.MapFrom(src => src.FromWarehouse))
                .ForMember(dest => dest.WarehouseCode2, opt => opt.MapFrom(src => src.ToWarehouse));
        }
    }
}
