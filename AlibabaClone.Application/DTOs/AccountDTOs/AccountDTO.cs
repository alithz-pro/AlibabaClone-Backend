using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class AccountDTO
    {
        public Guid Id { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Password { get; set; }
        public string? Email { get; set; }
        public Guid? PersonId { get; set; }
        public List<string> Roles { get; set; }
    }
}
