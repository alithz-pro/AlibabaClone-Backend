using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.CityDTOs
{
    public class CityDTO
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
    }
}
