using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class ProfileDTO
    {
        // From Account
        public string AccountPhoneNumber { get; set; }
        public string Email { get; set; }
        public decimal Balance { get; set; }

        // From Person
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IdNumber { get; set; }
        public string PersonPhoneNumber { get; set; }
        public DateTime? BirthDate { get; set; }

        // From BankAccount
        public string IBAN { get; set; }
        public string BankAccountNumber { get; set; }
        public string? CardNumber { get; set; }
    }
}
