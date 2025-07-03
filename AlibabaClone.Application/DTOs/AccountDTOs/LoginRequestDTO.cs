using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class LoginRequestDTO
    {
        public string PhoneNumber { get; set; } = null;
        public string Password { get; set; } = null;
    }
}
