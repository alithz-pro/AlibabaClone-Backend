using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.DTOs.TransportationDTOs
{
    public class TransportationSearchRequestDTO
    {
        public short? VehicleTypeId { get; set; }
        public Guid? FromCityId { get; set; }
        public Guid? ToCityId { get; set; }
        public DateTime? SatrtDateTime { get; set; }
        public DateTime? EndtDateTime { get; set; }
    }
}
