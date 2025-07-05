using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.AccountDTOs
{
    public class PersonDTO
    {
        public Guid Id { get; set; }

        public Guid CreatorAccountId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "National id is required")]
        [RegularExpression(@"^d{10}$", ErrorMessage = "Naitional id must be exactly 10 digits")]
        public string IdNumber { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public short GenderId { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Birth date is required")]
        public DateTime BirthDate { get; set; }

        public string EnglishFirstName { get; set; }
        public string EnglishLastName { get; set; }
    }
}
