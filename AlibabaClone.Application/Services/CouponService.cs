using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Services
{
    public class CouponService : ICouponService
    {

        #region [ - Ctor - ]
        public CouponService(ICouponRepository couponRepository, IAccountRepository accountRepository)
        {
            _couponRepository = couponRepository;
            _accountRepository = accountRepository;
        }
        #endregion

        #region [ - Field - ]
        private readonly ICouponRepository _couponRepository;
        private readonly IAccountRepository _accountRepository;
        #endregion

        #region [ - Methods - ]

        #region [ - ValidateCouponAsync(long accountId, CouponValidationRequestDTO couponValidationRequest) - ]
        public async Task<Result<DiscountDTO>> ValidateCouponAsync(Guid accountId, CouponValidationRequestDTO couponValidationRequest)
        {
            var account = _accountRepository.GetByIdAsync(accountId);
            if (account == null)
            {
                return Result<DiscountDTO>.Error("Account not found");
            }

            Coupon? coupon = new Coupon();

            //TODO not using try catch in service layer
            try
            {
                coupon = await _couponRepository.GetByCodeAsync(couponValidationRequest.Code);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (coupon == null)
            {
                return Result<DiscountDTO>.Success(new DiscountDTO
                {
                    IsValid = false,
                    DiscountAmount = 0,
                    Message = "Coupon not found"
                });
            }

            var discountAmount = coupon.MaxDiscountAmount;
            if(coupon.DiscountPercentage.HasValue)
            {
                discountAmount = Math.Min(discountAmount, couponValidationRequest.OriginalPrice * coupon.DiscountPercentage.Value);
                if (discountAmount < 0) discountAmount = 0;
            }

            return Result<DiscountDTO>.Success(new DiscountDTO
            {
                IsValid = true,
                DiscountAmount = discountAmount,
                Message = ""
            });
        }
        #endregion

        #region [ - CanBeUsedbyAccount(Coupon coupon, int usageCountByThisAccount, int totalUsageCount) - ]
        public string CanBeUsedbyAccount(Coupon coupon, int usageCountByThisAccount, int totalUsageCount)
        {
            if (!coupon.IsActive)
            {
                return "Coupon is not active";
            }
            if (coupon.IsExpired())
            {
                return "Coupon is expired";
            }
            if (usageCountByThisAccount >= coupon.MaxUsagesPerAccount)
            {
                return "This user cannot use this coupon anymore";
            }
            if (totalUsageCount >= coupon.MaxUsages)
            {
                return "This coupon cannot be used anymore";
            }
            return string.Empty;
        }
        #endregion

        #endregion
    }
}
