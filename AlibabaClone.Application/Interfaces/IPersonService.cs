using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface IPersonService
    {
        Task<Result<Guid>> UpsertAccountPersonAsync(Guid accountId, PersonDTO personDTO);
        Task<Result<Guid>> UpsertPersonAsync(Guid accountId, PersonDTO personDTO);
    }
}
