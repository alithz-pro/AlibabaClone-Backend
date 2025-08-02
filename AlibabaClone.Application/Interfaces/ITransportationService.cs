using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface ITransportationService
    {
        Task<Result<IEnumerable<TransportationSearchResultDTO>>> SearchTransportationsAsync(TransportationSearchRequestDTO searchRequest);
        Task<Result<List<TransportationSeatDTO>>> GetTransportationSeatsAsync(Guid transportationId);
    }
}
