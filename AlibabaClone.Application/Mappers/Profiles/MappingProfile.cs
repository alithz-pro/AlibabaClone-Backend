using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.CityDTOs;
using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.LocationAggregates;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AlibabaClone.Domain.Aggregates.VehicleAggregates;
using AlibabaClone.Domain.Enums;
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

            #region [ - CreateMap<Account, ProfileDTO>() - ]
            CreateMap<Account, ProfileDTO>()
                .ForMember(p => p.FirstName, opt => opt.MapFrom(a => a.Person != null ? a.Person.FirstName : ""))
                .ForMember(p => p.LastName, opt => opt.MapFrom(a => a.Person != null ? a.Person.LastName : ""))
                .ForMember(p => p.AccountPhoneNumber, opt => opt.MapFrom(a => a.PhoneNumber))
                .ForMember(p => p.Email, opt => opt.MapFrom(a => a.Email))
                .ForMember(p => p.PersonPhoneNumber, opt => opt.MapFrom(a => a.Person != null ? a.Person.PhoneNumber : ""))
                .ForMember(p => p.IdNumber, opt => opt.MapFrom(a => a.Person != null ? a.Person.IdNumber : ""))
                .ForMember(p => p.BirthDate, opt => opt.MapFrom(a => a.Person != null ? a.Person.BirthDate : (DateTime?)null))
                .ForMember(p => p.BankAccountNumber, opt => opt.MapFrom(a => a.BankAccount != null ? a.BankAccount.Number : ""))
                .ForMember(p => p.CardNumber, opt => opt.MapFrom(a => a.BankAccount != null ? a.BankAccount.CardNumber : ""))
                .ForMember(p => p.IBAN, opt => opt.MapFrom(a => a.BankAccount != null ? a.BankAccount.IBAN : ""))
                .ForMember(p => p.Balance, opt => opt.MapFrom(a => a.CurrentBalance));
            #endregion

            #region [ - CreateMap<Person, PersonDTO>() - ]
            CreateMap<Person, PersonDTO>()
                .ForMember(dto => dto.Id, opt => opt.MapFrom(p => p.Id))
                .ForMember(dto => dto.FirstName, opt => opt.MapFrom(p => p.FirstName))
                .ForMember(dto => dto.LastName, opt => opt.MapFrom(p => p.LastName))
                .ForMember(dto => dto.CreatorAccountId, opt => opt.MapFrom(p => p.CreatorAccountId))
                .ForMember(dto => dto.IdNumber, opt => opt.MapFrom(p => p.IdNumber))
                .ForMember(dto => dto.GenderId, opt => opt.MapFrom(p => p.GenderId))
                .ForMember(dto => dto.PhoneNumber, opt => opt.MapFrom(p => p.PhoneNumber))
                .ForMember(dto => dto.BirthDate, opt => opt.MapFrom(p => p.BirthDate))
                .ForMember(dto => dto.EnglishFirstName, opt => opt.MapFrom(p => p.EnglishFirstName))
                .ForMember(dto => dto.EnglishLastName, opt => opt.MapFrom(p => p.EnglishLastName))
                .ReverseMap();
            #endregion

            #region [ - CreateMap<TicketOrder, TicketOrderSummaryDTO>() - ]
            CreateMap<TicketOrder, TicketOrderSummaryDTO>()
                .ForMember(tos => tos.Id, opt => opt.MapFrom(to => to.Id))
                .ForMember(tos => tos.SerialNumber, opt => opt.MapFrom(to => to.SerialNumber))
                .ForMember(tos => tos.BoughtAt, opt => opt.MapFrom(to => to.CreatedAt))
                .ForMember(tos => tos.TotalPrice, opt => opt.MapFrom(to => to.Transaction != null ? to.Transaction.FinalAmount : 0))
                .ForMember(tos => tos.TravelStartDate, opt => opt.MapFrom(to => to.Transportation.StartDateTime))
                .ForMember(tos => tos.TravelEndDate, opt => opt.MapFrom(to => to.Transportation.EndDateTime))
                .ForMember(tos => tos.FromCity, opt => opt.MapFrom(to => to.Transportation.FromLocation.City.Title))
                .ForMember(tos => tos.ToCity, opt => opt.MapFrom(to => to.Transportation.ToLocation.City.Title))
                .ForMember(tos => tos.VehicleTypeId, opt => opt.MapFrom(to => to.Transportation.VehicleId))
                .ForMember(tos => tos.VehicleName, opt => opt.MapFrom(to => to.Transportation.Vehicle.Title))
                .ForMember(tos => tos.CompanyName, opt => opt.MapFrom(to => to.Transportation.Company.Title));
            #endregion

            #region [ - CreateMap<Transaction, TransactionDTO>() - ]
            CreateMap<Transaction, TransactionDTO>()
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => src.TransactionType.Title));

            CreateMap<TransactionDTO, Transaction>();
            #endregion

            #region [ - CreateMap<Seat, TransportationSeatDTO>() - ]
            CreateMap<Seat, TransportationSeatDTO>()
                    .ForMember(dest => dest.IsReserved, opt => opt.MapFrom(src => src.Tickets.Any(t => t.TicketStatusId == (int)TicketStatusEnum.Reserved)))
                    .ForMember(dest => dest.GenderId, opt => opt.MapFrom(src => src.Tickets.Any(t => t.TicketStatusId == (int)TicketStatusEnum.Reserved) ?
                    src.Tickets.First(t => t.TicketStatusId == (int)TicketStatusEnum.Reserved).Traveler.GenderId : (short?)null));
            #endregion
        }
    }
}
