using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransportationDTOs
{
    public class TravelerTicketDTO
    {
        public Guid Id { get; set; }
        public required string SerialNumber { get; set; }
        public required string TravelerName { get; set; }
        public DateTime BirthDate { get; set; }
        public required string SeatNumber { get; set; }
        public required string TicketStatus { get; set; }
        public string? CompanionName { get; set; }
        public string? Description { get; set; }
    }
}
