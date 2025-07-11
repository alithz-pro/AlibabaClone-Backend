using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransportationDTOs
{
    public class TicketOrderSummaryDTO
    {
        public Guid Id { get; set; }
        public string SerialNumber { get; set; }
        public DateTime BoughtAt { get; set; }

        // Transaction
        public decimal TotalPrice { get; set; }

        // Transportation
        public DateTime TravelStartDate { get; set; }
        public DateTime? TravelEndDate { get; set; }

        // City
        public string FromCity { get; set; }
        public string ToCity { get; set; }

        // Company
        public string CompanyName { get; set; }
        public string CompanyLogo { get; set; }

        // Vehicle
        public short VehicleTypeId { get; set; }
        public string VehicleName { get; set; }

    }
}
