using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface IAccountService
    {
        Task<Result<ProfileDTO>> GetProfileAsync(Guid accountId);
        Task<Result<Guid>> UpdateEmailAsync(Guid accountId, string newEmail);
        Task<Result<Guid>> UpdatePasswordAsync(Guid accountId, string oldPassword, string newPassword);
        Task<Result<Guid>> UpsertBankAccountAsync(Guid accountId, UpsertBankAccountDTO upsertBankAccount);
        Task<Result<List<PersonDTO>>> GetPeople(Guid accountId);
        Task<Result<List<TicketOrderSummaryDTO>>> GetTravels(Guid accountId);
        Task<Result<List<TravelerTicketDTO>>> GetTicketOrderTravelersDetails(Guid accountId, Guid ticketOrderId);
        Task<Result<List<TransactionDTO>>> GetAccountTransactions(Guid accountId);
        Task<Result<Guid>> TopUpAccount(Guid accountId, TopUpDTO topUp);
        Task<Result<Guid>> PayForTicketOrderAsync(Guid accountId, TicketOrderPaymentDTO ticketOrderPayment);
    }
}
