using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AlibabaClone.Domain.Enums;
using AlibabaClone.Domain.Framework.Interfaces;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.VehicleRepositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Services
{
    public class TicketOrderService : ITicketOrderService
    {
        #region [ - Ctor - ]
        public TicketOrderService(
                          IAccountService accountService,
                          IAccountRepository accountRepository,
                          IPersonService personService,
                          IPersonRepository personRepository,
                          ITransportationRepository transportationRepository,
                          ITicketOrderRepository ticketOrderRepository,
                          ITicketRepository ticketRepository,
                          ISeatRepository seatRepository,
                          ITransactionService transactionService,
                          ICouponService couponService,
                          ICouponRepository couponRepository,
                          ITransportationLockService transportationLockService,
                          IPdfGenerator pdfGeneratorService,
                          IVehicleRepository vehicleRepository,
                          IUnitOfWork unitOfWork,
                          IMapper mapper
            )
        {
            _accountService = accountService;
            _accountRepository = accountRepository;
            _personService = personService;
            _personRepository = personRepository;
            _transportationRepository = transportationRepository;
            _ticketOrderRepository = ticketOrderRepository;
            _ticketRepository = ticketRepository;
            _seatRepository = seatRepository;
            _transactionService = transactionService;
            _couponService = couponService;
            _couponRepository = couponRepository;
            _transportationLockService = transportationLockService;
            _pdfGeneratorService = pdfGeneratorService;
            _vehicleRepository = vehicleRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #endregion

        #region [ - Fields - ]
        private readonly IAccountService _accountService;
        private readonly IAccountRepository _accountRepository;
        private readonly IPersonService _personService;
        private readonly IPersonRepository _personRepository;
        private readonly ITransportationRepository _transportationRepository;
        private readonly ITicketOrderRepository _ticketOrderRepository;
        private readonly ITicketRepository _ticketRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly ITransactionService _transactionService;
        private readonly ICouponService _couponService;
        private readonly ICouponRepository _couponRepository;
        private readonly IPdfGenerator _pdfGeneratorService;
        private readonly ITransportationLockService _transportationLockService;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        #endregion

        #region [ - Methods - ]

        #region [ - CreateTicketOrderAsync(Guid accountId, CreateTicketOrderDTO createTicketOrder) - ]
        public async Task<Result<Guid>> CreateTicketOrderAsync(Guid accountId, CreateTicketOrderDTO createTicketOrder)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return Result<Guid>.Error("Account not found");

            var transportation = await _transportationRepository.GetByIdAsync(createTicketOrder.TransportationId);
            if (transportation == null) return Result<Guid>.Error("Transportation not found");

            using (await _transportationLockService.AcquireLockAsync(createTicketOrder.TransportationId))
            {
                var baseAmount = transportation.BasePrice * createTicketOrder.Travelers.Count;
                if (account.CurrentBalance < baseAmount) return Result<Guid>.Error("Not enough money");

                var seatCheck = ValidateTransportationAndSeats(transportation, createTicketOrder.Travelers);
                if (!string.IsNullOrEmpty(seatCheck)) return Result<Guid>.Error(seatCheck);

                var finalAmount = baseAmount;
                Guid? couponId = null;
                if (!string.IsNullOrEmpty(createTicketOrder.CouponCode))
                {
                    var couponCheck = await _couponService.ValidateCouponAsync(accountId, new CouponValidationRequestDTO { Code = createTicketOrder.CouponCode, OriginalPrice = baseAmount });
                    var coupon = await _couponRepository.GetByCodeAsync(createTicketOrder.CouponCode);
                    if (couponCheck.IsSuccess == false || (couponCheck.Data?.IsValid ?? false) == false || coupon == null)
                    {
                        return Result<Guid>.Error("Coupon code is not valid");
                    }
                    couponId = coupon.Id;
                    finalAmount = baseAmount - couponCheck.Data.DiscountAmount;
                }

                await AssignSeatsIfDynamic(transportation.VehicleId, createTicketOrder.Travelers);
                await UpsertTravelers(account.Id, createTicketOrder.Travelers);

                var ticketOrder = new TicketOrder
                {
                    BuyerId = account.Id,
                    CreatedAt = DateTime.UtcNow,
                    Description = "",
                    SerialNumber = Guid.NewGuid().ToString("N"),
                    TransportationId = createTicketOrder.TransportationId,
                };
                await _ticketOrderRepository.AddAsync(ticketOrder);

                foreach (var traveler in createTicketOrder.Travelers)
                {
                    if (traveler.SeatId.HasValue == false)
                    {
                        return Result<Guid>.Error("Something went wrong");
                    }
                    var ticket = new Ticket
                    {
                        CreatedAt = DateTime.UtcNow,
                        Description = traveler.Description,
                        SeatId = traveler.SeatId.Value,
                        SerialNumber = Guid.NewGuid().ToString("N"),
                        TicketOrder = ticketOrder,
                        TicketStatusId = 1,
                        TravelerId = traveler.Id,
                    };
                    await _ticketRepository.AddAsync(ticket);
                }

                var ticketOrderPayment = new TicketOrderPaymentDTO()
                {
                    TicketOrderId = ticketOrder.Id,
                    BaseAmount = baseAmount,
                    FinalAmount = finalAmount,
                    CouponId = couponId
                };

                await _unitOfWork.SaveChangesAsync();
                await _accountService.PayForTicketOrderAsync(account.Id, ticketOrderPayment);
                return Result<Guid>.Success(ticketOrder.Id);
            }

            throw new NotImplementedException();
        }
        #endregion

        #region [ - GenerateTicketsPdfAsync(Guid accountId, Guid ticketOrderId) - ]
        public async Task<Result<byte[]>> GenerateTicketsPdfAsync(Guid accountId, Guid ticketOrderId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return Result<byte[]>.Error("Account not found");

            var ticketOrder = await _ticketOrderRepository.FindAndLoadAllDetailsAsync(ticketOrderId);
            if (ticketOrder == null) return Result<byte[]>.Error("Transportation not found");
            if (ticketOrder.BuyerId != accountId) return Result<byte[]>.Error("Wrong Transportation");
            var data = _pdfGeneratorService.GenerateTicketsPdf(ticketOrder);
            return Result<byte[]>.Success(data);
        }
        #endregion

        #region [ - UpsertTravelers(Guid id, List<CreateTravelerTicketDTO> travelers) - ]
        private async Task UpsertTravelers(Guid id, List<CreateTravelerTicketDTO> travelers)
        {
            foreach (var traveler in travelers)
            {
                var person = (await _personRepository.FindAsync(x => x.IdNumber == traveler.IdNumber && x.CreatorAccountId == id)).FirstOrDefault();
                if (person != null)
                {
                    traveler.Id = person.Id;
                }

                traveler.CreatorAccountId = id;
                var result = await _personService.UpsertPersonAsync(id, _mapper.Map<PersonDTO>(traveler));
                traveler.Id = result.Data;
            }
        }
        #endregion

        #region [ - AssignSeatsIfDynamic(Guid vehicleId, List<CreateTravelerTicketDTO> travelers) - ]
        private async Task AssignSeatsIfDynamic(Guid vehicleId, List<CreateTravelerTicketDTO> travelers)
        {
            var allSeats = await _seatRepository.GetSeatsByVehicleId(vehicleId);
            var reservedSeats = allSeats.Where(x => x.Tickets.Any(y => y.TicketStatusId == (int)TicketStatusEnum.Reserved));
            var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);

            if (vehicle.VehicleTypeId == (int)VehicleTypeEnum.Bus)
            {
                var seatIdsToReserve = travelers.Select(x => x.SeatId ?? Guid.Empty).ToList();
                if (seatIdsToReserve.Intersect(reservedSeats.Select(x => x.Id)).Any() || seatIdsToReserve.Any(x => x == Guid.Empty))
                {
                    throw new Exception();
                }
            }
            else
            {
                var freeSeats = allSeats.Where(x => x.Tickets.All(y => y.TicketStatusId != (int)TicketStatusEnum.Reserved)).ToList();
                int i = 0;
                travelers.ForEach(x =>
                {
                    x.SeatId = freeSeats[i].Id;
                    i++;
                });
            }
        }
        #endregion

        #region [ - ValidateTransportationAndSeats(Transportation? transportation, List<CreateTravelerTicketDto> travelers) - ]
        private string ValidateTransportationAndSeats(Transportation? transportation, List<CreateTravelerTicketDTO> travelers)
        {
            if (transportation == null) return "Transportation not found";
            if (transportation.StartDateTime <= DateTime.Now) return "Too late to reserve";
            if (transportation.RemainingCapacity < travelers.Count) return "No place";
            return "";
        }
        #endregion

        #endregion
    }
}
