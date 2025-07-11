using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class UpdatePasswordDTO
    {
        [Required(ErrorMessage = "Old password is required")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "New password is required")]
        [MinLength(6, ErrorMessage = "Passwords must be at least 6 characters long")]
        public string NewPassword { get; set; }

        [Compare(nameof(NewPassword), ErrorMessage = "New passwords do not match")]
        public string ConfirmNewPassword { get; set; }
    }
}
