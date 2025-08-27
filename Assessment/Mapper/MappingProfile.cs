using Assessment.DTOs;
using Assessment.Models;
using AutoMapper;

namespace Assessment.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Vendor, VendorDto>();
            CreateMap<CreateVendorDto, Vendor>();

            CreateMap<Customer, CustomerDto>();
            CreateMap<CreateCustomerDto, Customer>();

            CreateMap<Item, ItemDto>();
            CreateMap<CreateItemDto, Item>();

            CreateMap<PurchaseInvoice, PurchaseInvoiceDto>()
                .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor.Name));
            CreateMap<PurchaseInvoiceDetail, PurchaseInvoiceDetailDto>()
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item.Name));
            CreateMap<CreatePurchaseInvoiceDto, PurchaseInvoice>();
            CreateMap<CreatePurchaseInvoiceDetailDto, PurchaseInvoiceDetail>();

            CreateMap<SalesInvoice, SalesInvoiceDto>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Name));
            CreateMap<SalesInvoiceDetail, SalesInvoiceDetailDto>()
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item.Name));
            CreateMap<CreateSalesInvoiceDto, SalesInvoice>();
            CreateMap<CreateSalesInvoiceDetailDto, SalesInvoiceDetail>();
        }
    }

}
