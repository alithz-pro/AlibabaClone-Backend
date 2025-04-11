using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransportationDTOs
{
    public class TransportationSearchResultDTO
    {
        public Guid Id { get; set; }
        public required string CompanyTitle { get; set; }
        public required string FromLocationTitle { get; set; }
        public required string ToLocationTitle { get; set; }
        public required string FromCityTitle { get; set; }
        public required string TOCityTitle { get; set; }
        public DateTime SatrtDateTime { get; set; }
        public DateTime? EndtDateTime { get; set; }
        public decimal Price { get; set; }
    }
}
