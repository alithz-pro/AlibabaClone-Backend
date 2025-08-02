using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransportationDTOs
{
    public class TransportationSeatDTO
    {
        public Guid Id { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsVIP { get; set; }
        public bool IsAvailable { get; set; }
        public string? Description { get; set; }
        public bool IsReserved { get; set; }
        public short? GenderId { get; set; }
    }
}
