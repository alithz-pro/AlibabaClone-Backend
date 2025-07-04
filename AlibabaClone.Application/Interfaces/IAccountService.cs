using AlibabaClone.Application.DTOs.AccountDTOs;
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
    }
}
