using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class UpsertBankAccountDTO
    {
        public string? IBAN { get; set; }
        public string? CardNumber { get; set; }
        public string? Number { get; set; }
    }
}
