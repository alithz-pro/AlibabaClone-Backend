using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface ITransactionService
    {
        Task<Result<Guid>> CreateAsync(Guid accountId, TransactionDTO transaction);
        Task<Result<Guid>> CreateTopUpAsync(Guid accountId, TopUpDTO topUp);
    }
}
