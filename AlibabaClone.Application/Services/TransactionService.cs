using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Enums;
using AlibabaClone.Domain.Framework.Interfaces;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Services
{
    public class TransactionService : ITransactionService
    {
        #region [ - Ctor - ]
        public TransactionService(ITransactionRepository transactionRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {                         
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #endregion

        #region [ - Fields - ]
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        #endregion

        #region [ - Methods - ]

        #region [ - CreateAsync(Guid accountId, TransactionDTO transaction) - ]
        public async Task<Result<Guid>> CreateAsync(Guid accountId, TransactionDTO transactionDTO)
        {
            var transaction = new Transaction();
            _mapper.Map(transactionDTO, transaction);
            transaction.Id = accountId;

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(transaction.Id);
        }
        #endregion

        #region [ - CreateTopUpAsync(Guid accountId, TopUpDTO topUp) - ]
        public async Task<Result<Guid>> CreateTopUpAsync(Guid accountId, TopUpDTO topUp)
        {
            Transaction transaction = new Transaction()
            {
                AccountId = accountId,
                CreatedAt = DateTime.UtcNow,
                Description = "Top-up at " + DateTime.UtcNow,
                BaseAmount = topUp.Amount,
                FinalAmount = topUp.Amount,
                SerialNumber = Guid.NewGuid().ToString("N"),
                TransactionTypeId = (int)TransactionTypeEnum.Deposit,
                CouponId = null,
                TicketOrderId = Guid.Empty,
            };

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(transaction.Id);
        }
        #endregion

        #endregion
    }
}
