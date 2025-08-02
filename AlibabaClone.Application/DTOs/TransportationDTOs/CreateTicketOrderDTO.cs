using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransportationDTOs
{
    public class CreateTicketOrderDTO
    {
        public Guid TransportationId { get; set; }
        public string? CouponCode { get; set; }
        public List<CreateTravelerTicketDTO> Travelers { get; set; } = [];
    }
}
