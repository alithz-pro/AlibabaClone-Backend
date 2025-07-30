using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransactionDTOs
{
    public class CouponValidationRequestDTO
    {
        public required string Code { get; set; }
        public decimal OriginalPrice { get; set; }
    }
}
