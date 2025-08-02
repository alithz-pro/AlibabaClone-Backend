using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface ITicketOrderService
    {
        Task<Result<Guid>> CreateTicketOrderAsync(Guid accountId, CreateTicketOrderDTO createTicketOrder);
        Task<Result<byte[]>> GenerateTicketsPdfAsync(Guid accountId, Guid ticketOrderId);
    }
}
