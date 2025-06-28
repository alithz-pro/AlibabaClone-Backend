using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Domain.Framework.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlibabaClone.Application.DTOs.CityDTOs;
using AlibabaClone.Application.Utils;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;

namespace AlibabaClone.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        #region [ - Ctor - ]
        public AuthenticationService(IAccountRepository accountRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {                            
            _accountRepository = accountRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region [ - Props - ]
        private readonly IAccountRepository _accountRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        #endregion

        #region [ - Methods - ]

        #region [ - Task<Result<AuthenticationResponseDTO>> LoginAsync(LoginRequestDTO loginRequest) - ]
        public async Task<Result<AuthenticationResponseDTO>> LoginAsync(LoginRequestDTO loginRequest)
        {
            var accountDTO = _mapper.Map<AccountDTO>(await _accountRepository.GetByPhoneNumberAsync(loginRequest.PhoneNumber));
            if (accountDTO == null || !PasswordHasher.VerifyPassword(loginRequest.Password, accountDTO.Password))
            {
                return Result<AuthenticationResponseDTO>.Error(null, "Invalid phone number or password");
            }

            var response = new AuthenticationResponseDTO
            {
                Id = accountDTO.Id,
                PhoneNumber = accountDTO.PhoneNumber,
                Roles = accountDTO.Roles,
            };

            return Result<AuthenticationResponseDTO>.Success(response);
        }
        #endregion

        #region [ - Task<Result<AuthenticationResponseDTO>> RegisterAsync(RegisterRequestDTO registerRequest) - ]
        public async Task<Result<AuthenticationResponseDTO>> RegisterAsync(RegisterRequestDTO registerRequest)
        {
            var exsisting = await _accountRepository.GetByPhoneNumberAsync(registerRequest.PhoneNumber);
            if (exsisting != null)
            {
                return Result<AuthenticationResponseDTO>.Error(null, "Phone number has already registered");
            }

            if (!IsPasswordStrong(registerRequest.Password))
            {
                return Result<AuthenticationResponseDTO>.Error(null, "Password must be at least 8 characters and include both digits and letters");
            }

            var accountDTO = new AccountDTO
            {
                Id = registerRequest.Id,
                PhoneNumber = registerRequest.PhoneNumber,
                Password = PasswordHasher.HashPassword(registerRequest.Password),
                Roles = new List<string> {"User"}
            };

            await _accountRepository.AddAsync(_mapper.Map<Account>(accountDTO));
            await _unitOfWork.SaveChangesAsync();

            var account = await _accountRepository.GetByPhoneNumberAsync(accountDTO.PhoneNumber);
            var accountRole = new AccountRole
            {
                AccountId = account.Id,
                RoleId = 1 //TODO: make this better?
            };

            await _accountRepository.AddAccountRoleAsync(accountRole);
            await _unitOfWork.SaveChangesAsync();

            var response = new AuthenticationResponseDTO
            {
                Id = account.Id,
                PhoneNumber = account.PhoneNumber,
                Roles = new List<string> { "User" } // TODO: fetch roles from account or probably first map account to accountDTO
            };

            return Result<AuthenticationResponseDTO>.Success(response);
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

        #endregion
    }
}
