using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Application.Utils;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AlibabaClone.Domain.Enums;
using AlibabaClone.Domain.Framework.Interfaces;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountsRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Services
{
    public class AccountService : IAccountService
    {
        #region [ - Ctor - ]
        public AccountService(IAccountRepository accountRepository, 
                              IBankAccountRepository bankAccountRepository,
                              IPersonRepository personRepository,
                              ITicketOrderRepository ticketOrderRepository,
                              ITicketRepository ticketRepository,
                              ITransactionRepository transactionRepository,
                              ITransactionService transactionService,
                              IUnitOfWork unitOfWork,
                              IMapper mapper)
        {
            _accountRepository = accountRepository;
            _bankAccountRepository = bankAccountRepository;
            _personRepository = personRepository;
            _ticketOrderRepository = ticketOrderRepository;
            _ticketRepository = ticketRepository;
            _transactionRepository = transactionRepository;
            _transactionService = transactionService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #endregion

        #region [ - Fields - ]
        private readonly IAccountRepository _accountRepository;
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly IPersonRepository _personRepository;
        private readonly ITicketOrderRepository _ticketOrderRepository;
        private readonly ITicketRepository _ticketRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ITransactionService _transactionService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        #endregion

        #region [ - Methods - ]

        #region [ - GetProfileAsync(Guid accountId) - ]
        public async Task<Result<ProfileDTO>> GetProfileAsync(Guid accountId)
        {
            var result = await _accountRepository.GetProfileAsync(accountId);
            if (result == null)
                return Result<ProfileDTO>.NotFound(null);

            return Result<ProfileDTO>.Success(_mapper.Map<ProfileDTO>(result));
        }
        #endregion

        #region [ - UpdateEmailAsync(Guid accountId, string newEmail) - ]
        public async Task<Result<Guid>> UpdateEmailAsync(Guid accountId, string newEmail)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) throw new Exception("Account not found");

            var accountByNewEmail = await _accountRepository.GetByEmailAsync(newEmail);
            if (accountByNewEmail != null)
            {
                if (accountByNewEmail.Id != accountId)
                {
                    return Result<Guid>.Error(account.Id, "This email has been used by another account");
                }
                else
                {
                    return Result<Guid>.Success(account.Id);
                }
            }

            account.Email = newEmail;
            _accountRepository.Update(account);
            _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(account.Id);
        }
        #endregion

        #region [ - UpdatePasswordAsync(Guid accountId, string oldPassword, string newPassword) - ]
        public async Task<Result<Guid>> UpdatePasswordAsync(Guid accountId, string oldPassword, string newPassword)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) throw new Exception("Account not found");

            if (!PasswordHasher.VerifyPassword(oldPassword, account.Password))
            {
                return Result<Guid>.Error(account.Id, "Invalid old password");
            }

            if (!IsPasswordStrong(newPassword))
            {
                return Result<Guid>.Error(account.Id, "New Password must be at least 8 characters and contains both digits and letters");
            }

            account.Password = PasswordHasher.HashPassword(newPassword);
            _accountRepository.Update(account);
            _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(account.Id);
        }
        #endregion

        #region [ - UpsertBankAccountAsync(Guid accountId, UpsertBankAccountDTO upsertBankAccount) - ]
        public async Task<Result<Guid>> UpsertBankAccountAsync(Guid accountId, UpsertBankAccountDTO upsertBankAccount)
        {
            var error = ValidateBankInfo(upsertBankAccount);
            if (string.IsNullOrEmpty(error) == false)
                return Result<Guid>.Error(Guid.Empty, error);

            var bankAccount = await _bankAccountRepository.GetByAccountIdAsync(accountId);
            if (bankAccount == null)
            {
                bankAccount = new Domain.Aggregates.AccountAggregates.BankAccount()
                {
                    AccountId = accountId,
                    Number = upsertBankAccount.Number,
                    CardNumber = upsertBankAccount.CardNumber,
                    IBAN = upsertBankAccount.IBAN
                };

                await _bankAccountRepository.AddAsync(bankAccount);
            }
            else
            {
                bankAccount.Number = upsertBankAccount.Number;
                bankAccount.CardNumber = upsertBankAccount.CardNumber;
                bankAccount.IBAN = upsertBankAccount.Number;

                _bankAccountRepository.Update(bankAccount);
            }

            await _unitOfWork.SaveChangesAsync();
            return Result<Guid>.Success(accountId);
        }
        #endregion

        #region [ - GetPeople(Guid accountId) - ]
        public async Task<Result<List<PersonDTO>>> GetPeople(Guid accountId)
        {
            var people = await _personRepository.GetAllByCreatorAccountIdAsync(accountId);
            if (people != null)
            {
                return Result<List<PersonDTO>>.Success(_mapper.Map<List<PersonDTO>>(people));
            }

            return Result<List<PersonDTO>>.NotFound(null);
        }
        #endregion

        #region [ - GetTravels(Guid accountId) - ]
        public async Task<Result<List<TicketOrderSummaryDTO>>> GetTravels(Guid accountId)
        {
            var result = await _ticketOrderRepository.GetAllByBuyerId(accountId);
            if (result != null)
            {
                return Result<List<TicketOrderSummaryDTO>>.Success(_mapper.Map<List<TicketOrderSummaryDTO>>(result));
            }

            return Result<List<TicketOrderSummaryDTO>>.NotFound(null);
        }
        #endregion

        #region [ - GetTicketOrderTravelersDetails(Guid accountId, Guid ticketOrderId) - ]
        public async Task<Result<List<TravelerTicketDTO>>> GetTicketOrderTravelersDetails(Guid accountId, Guid ticketOrderId)
        {
            var result = await _ticketRepository.GetAllTicketsByTicketOrderId(ticketOrderId);
            if (result != null)
            {
                if (result.Count > 0 && result.First().TicketOrder.BuyerId != accountId)
                {
                    return Result<List<TravelerTicketDTO>>.Unauthorized(null);
                }

                return Result<List<TravelerTicketDTO>>.Success(_mapper.Map<List<TravelerTicketDTO>>(result));
            }

            return Result<List<TravelerTicketDTO>>.NotFound(null);
        }
        #endregion

        #region [ - GetAccountTransactions(Guid accountId) - ]
        public async Task<Result<List<TransactionDTO>>> GetAccountTransactions(Guid accountId)
        {
            var result = await _transactionRepository.GetTransactionsByAccountIdAsync(accountId);
            if(result != null)
                return Result<List<TransactionDTO>>.Success(_mapper.Map<List<TransactionDTO>>(result));

            return Result<List<TransactionDTO>>.NotFound(null);
        }
        #endregion

        #region [ - TopUpAccount(Guid accountId, TopUpDTO topUp) - ]
        public async Task<Result<Guid>> TopUpAccount(Guid accountId, TopUpDTO topUp)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return Result<Guid>.Error("Account not found");

            account.Deposit(topUp.Amount);
            _accountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync();
            var transactionId = await _transactionService.CreateTopUpAsync(accountId, topUp);

            return Result<Guid>.Success(transactionId.Data);
        }
        #endregion

        #region [ - PayForTicketOrderAsync(Guid accountId, TicketOrderPaymentDTO ticketOrderPayment) - ]
        public async Task<Result<Guid>> PayForTicketOrderAsync(Guid accountId, TicketOrderPaymentDTO ticketOrderPayment)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return Result<Guid>.Error("Account not found");

            if (account.CurrentBalance < ticketOrderPayment.FinalAmount) return Result<Guid>.Error("Not enough money");
            account.Withdraw(ticketOrderPayment.FinalAmount);
            _accountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync();

            TransactionDTO dto = new TransactionDTO
            {
                CreatedAt = DateTime.UtcNow,
                Description = "Withdraw money to pay for ticket order: " + ticketOrderPayment.TicketOrderId,
                BaseAmount = ticketOrderPayment.BaseAmount,
                FinalAmount = ticketOrderPayment.FinalAmount,
                SerialNumber = Guid.NewGuid().ToString("N"),
                TicketOrderId = ticketOrderPayment.TicketOrderId,
                TransactionTypeId = (int)TransactionTypeEnum.Withdraw,
                TransactionType = TransactionTypeEnum.Withdraw.ToString(),
                CouponId = ticketOrderPayment.CouponId,
            };

            return await _transactionService.CreateAsync(accountId, dto);
        }
        #endregion


        #region [ - IsPasswordStrong(string password) - ]
        private bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasDigit = password.Any(char.IsDigit);
            bool hasLetter = password.Any(char.IsLetter);
            return hasDigit && hasLetter;
        }
        #endregion

        #region [ - ValidateBankInfo(UpdateBankAccountDTO updateBankAccount) - ]
        private string ValidateBankInfo(UpsertBankAccountDTO upsertBankAccount)
        {
            if (!string.IsNullOrEmpty(upsertBankAccount.IBAN) && upsertBankAccount.IBAN.Length != 24 && upsertBankAccount.IBAN.Any(x => char.IsDigit(x) == false))
                return "IBAN must be 24 digits";

            if (!string.IsNullOrEmpty(upsertBankAccount.CardNumber))
            {
                var digitsOnly = upsertBankAccount.CardNumber.Replace("-", "");
                if (digitsOnly.Length != 16 || !digitsOnly.All(char.IsDigit))
                    return "Invalid Card Number format";
            }
            return "";
        }
        #endregion

        #endregion
    }
}
