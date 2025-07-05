using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class UpdateBankAccountDTO
    {
        [MinLength(24)]
        [MaxLength(24)]
        public string? IBAN { get; set; }

        [MinLength(16)]
        [MaxLength(16)]
        public string? CardNumber { get; set; }

        [MinLength(8)]
        public string? Number { get; set; }
    }
}
