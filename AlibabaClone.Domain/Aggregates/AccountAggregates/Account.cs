using AlibabaClone.Domain.Aggregates.AccountAggregates;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace AlibabaClone.Domain.Aggregates.AccountsAggregates
{
    public class Account : Framework.Base.Entity<Guid>
    {
        public Account() {   }

        public Guid? PersonId { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Password { get; set; }
        public string? Email { get; set; }
        public decimal CurrentBalance { get; set; }

        public virtual Person? Person { get; set; }
        public virtual BankAccount? BankAccount { get; set; }
        public virtual ICollection<TransactionAggregates.Transaction> Transactions { get; set; }
        public virtual ICollection<AccountRole> AccountRoles { get; set; }
        public virtual ICollection<TicketOrder>? BoughtTicketOrders { get; set; }
        public virtual ICollection<Coupon>? Coupons { get; set; }
        public virtual ICollection<Person> CreatedPeople { get; set; }


        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Amount must be positive");

            CurrentBalance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > CurrentBalance)
                throw new InvalidOperationException("Invalid Operation");

            CurrentBalance -= amount;
        }
    }
}
