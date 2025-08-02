using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AlibabaClone.Domain.Framework.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.VehicleRepositories;

namespace AlibabaClone.Application.Services
{
    public class TransportationService : ITransportationService
    {
        #region [ - Ctor - ]
        public TransportationService(ITransportationRepository transportationRepository,
            IUnitOfWork unitOfWork, IMapper mapper)
        {
            _transportationRepository = transportationRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #endregion

        #region [ - Fields - ]

        private readonly ITransportationRepository _transportationRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        #endregion

        #region [ - Methods - ]

        #region [ - SearchTransportationsAsync(TransportationSearchRequestDTO searchRequest) - ]
        public async Task<Result<IEnumerable<TransportationSearchResultDTO>>> SearchTransportationsAsync(TransportationSearchRequestDTO searchRequest)
        {
            var result = await _transportationRepository.SearchTransportationsAsync
                (searchRequest.VehicleTypeId, searchRequest.FromCityId, searchRequest.ToCityId,
                 searchRequest.SatrtDateTime, searchRequest.EndtDateTime);

            if (result.Any())
            {
                var searchResults = _mapper.Map<IEnumerable<TransportationSearchResultDTO>>(result);
                return Result<IEnumerable<TransportationSearchResultDTO>>.Success(searchResults);
            }

            return Result<IEnumerable<TransportationSearchResultDTO>>.NotFound(null);
        }
        #endregion

        #region [ - GetTransportationSeatsAsync(Guid transportationId) - ]
        public async Task<Result<List<TransportationSeatDTO>>> GetTransportationSeatsAsync(Guid transportationId)
        {
            var transportation = await _transportationRepository.GetByIdAsync(transportationId);
            if (transportation == null)
            {
                return Result<List<TransportationSeatDTO>>.Error("Transportation not found");
            }

            var seats = await _seatRepository.GetSeatsByVehicleId(transportation.VehicleId);
            if (seats == null || seats.Count != 0)
            {
                return Result<List<TransportationSeatDTO>>.Success(_mapper.Map<List<TransportationSeatDTO>>(seats));
            }

            return Result<List<TransportationSeatDTO>>.NotFound(null);
        }
        #endregion

        #endregion
    }
}
