using Products.Entities;
using Stock.Mappers.Converters;
using Stock.Models;
using Vouchers.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Stock.Mappers
{
    public class VoucherItemProfile : ProfileMapper
    {
        public VoucherItemProfile()
        {
            // Phiếu nhập kho
            CreateMap<string, ProductImportModel>().ConvertUsing<ProductModelConverter>();
            CreateMap<ProductImportModel, string>().ConvertUsing<ProductModelConverter>();
            CreateMap<Product, ProductImportModel>().ReverseMap();
            CreateMap<VoucherItem, VoucherImportItemModel>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductCode));
            CreateMap<VoucherImportItemModel, VoucherItem>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Product));

            // Phiếu xuất kho
            CreateMap<string, ProductExportModel>().ConvertUsing<ProductModelConverter>();
            CreateMap<ProductExportModel, string>().ConvertUsing<ProductModelConverter>();
            CreateMap<Product, ProductExportModel>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit))
                .ForMember(dest => dest.Inventory, opt => opt.Ignore());
            CreateMap<ProductExportModel, Product>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit));
            CreateMap<VoucherItem, VoucherExportItemModel>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductCode));
            CreateMap<VoucherExportItemModel, VoucherItem>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Product));

            // Phiếu điều chuyển kho
            CreateMap<string, ProductTransferModel>().ConvertUsing<ProductModelConverter>();
            CreateMap<ProductTransferModel, string>().ConvertUsing<ProductModelConverter>();
            CreateMap<Product, ProductTransferModel>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit))
                .ForMember(dest => dest.Inventory, opt => opt.Ignore());
            CreateMap<ProductTransferModel, Product>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit));
            CreateMap<VoucherItem, VoucherTransferItemModel>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductCode));
            CreateMap<VoucherTransferItemModel, VoucherItem>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Product));
        }
    }
}
