using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface ICouponService
    {
        Task<Result<DiscountDTO>> ValidateCouponAsync(Guid accountId, CouponValidationRequestDTO couponValidationRequest);
    }
}
