using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        public string PlateNumber { get; set; }

        public string Model { get; set; }

        public string Color { get; set; }

        public string VehicleType { get; set; }
    }
}
