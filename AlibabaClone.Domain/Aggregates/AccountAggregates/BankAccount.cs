using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Framework.Base;
using AlibabaClone.Domain.Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Aggregates.AccountAggregates
{
    public class BankAccount : Entity<Guid>
    {
        public Guid AccountId { get; set; }
        public string BankName { get; set; }
        public string CardNumber { get; set; }
        public string IBAN { get; set; }
        public string BankAccountNumber { get; set; }

        public virtual Account Account { get; set; }
    }
}
