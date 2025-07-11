using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransactionDTOs
{
    public class TransactionDTO
    {
        public Guid Id { get; set; }
        public Guid? TicketOrderId { get; set; }
        public Guid? CouponId { get; set; }
        public DateTime CreatedAt { get; set; }
        public short TransactionTypeId { get; set; }
        public string TransactionType { get; set; }
        public string Description { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string SerialNumber { get; set; }

    }
}
