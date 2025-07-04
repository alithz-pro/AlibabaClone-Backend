using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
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
        public AccountService(IAccountRepository accountRepository, IMapper mapper)
        {
            _accountRepository = accountRepository;
            _mapper = mapper;
        }
        #endregion

        #region [ - Props - ]
        private readonly IAccountRepository _accountRepository;
        private readonly IMapper _mapper;
        #endregion

        #region [ - Method - ]

        #region [ - GetProfileAsync(Guid accountId) - ]
        public async Task<Result<ProfileDTO>> GetProfileAsync(Guid accountId)
        {
            var result = await _accountRepository.GetProfileAsync(accountId);
            if (result == null)
                return Result<ProfileDTO>.NotFound(null);

            return Result<ProfileDTO>.Success(_mapper.Map<ProfileDTO>(result));
        }
        #endregion

        #endregion
    }
}
