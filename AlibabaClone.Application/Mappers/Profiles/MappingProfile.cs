using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.CityDTOs;
using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.LocationAggregates;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Mappers.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region [ - CreateMap<Transportation, TransportationSearchResultDTO>() - ]
            CreateMap<Transportation, TransportationSearchResultDTO>()

                    .ForMember(tsr => tsr.CompanyTitle,
                    opt => opt.MapFrom(t => t.Company.Title))

                    .ForMember(tsr => tsr.FromCityTitle,
                    opt => opt.MapFrom(t => t.FromLocation.Title))

                    .ForMember(tsr => tsr.ToLocationTitle,
                    opt => opt.MapFrom(t => t.ToLocation.Title))

                    .ForMember(tsr => tsr.FromCityTitle,
                    opt => opt.MapFrom(t => t.FromLocation.City.Title))

                    .ForMember(tsr => tsr.ToCityTitle,
                    opt => opt.MapFrom(t => t.ToLocation.City.Title));
            #endregion

            #region [ - CreateMap<City, CityDTO>().ReverseMap() - ]
            CreateMap<City, CityDTO>().ReverseMap();
            #endregion

            #region [ - CreateMap<Account, AccountDTO>() - ]
            CreateMap<Account, AccountDTO>()
                .ForMember(a => a.Roles, opt => opt.MapFrom(src => src.AccountRoles.Select(ar => ar.Role.Title).ToList()));

            CreateMap<AccountDTO, Account>()
                .ForMember(ad => ad.AccountRoles, opt => opt.Ignore());
            #endregion
        }
    }
}
