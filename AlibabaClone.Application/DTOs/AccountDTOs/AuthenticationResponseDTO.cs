using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class AuthenticationResponseDTO
    {
        public Guid Id { get; set; }
        public string token { get; set; }
        public string PhoneNumber { get; set; } = null;
        public List<string> Roles { get; set; }
    }
}
