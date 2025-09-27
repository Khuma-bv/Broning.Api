using AutoMapper;
using Broning.Models.Domain;
using Broning.Models.DTO;
using Newtonsoft.Json;

namespace Broning.Mapping
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<AddProviderDto, Provider>().ReverseMap();
            CreateMap<Provider, ProviderDto>().ReverseMap();
            CreateMap<ProviderDto, AddProviderDto>().ReverseMap();
            CreateMap<UpdateProviderDto, Provider>().ReverseMap();


            CreateMap<Service, ServiceDto>().ReverseMap();
            CreateMap<Service, AddServiceDto>().ReverseMap();
            CreateMap<ServiceDto, AddServiceDto>().ReverseMap();
            CreateMap<UpdateServiceDto, Service>().ReverseMap();


            CreateMap<AddBookingDto, Booking>()
                .ForMember(dest => dest.Details,
                           opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.DetailsDict)));

            CreateMap<UpdateBookingDto, Booking>()
                .ForMember(dest => dest.Details,
                           opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.DetailsDict)));

            // Booking -> BookingDto
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.DetailsDict,
                           opt => opt.MapFrom(src =>
                               JsonConvert.DeserializeObject<Dictionary<string, string>>(src.Details ?? "{}")));

        }
    }
}
