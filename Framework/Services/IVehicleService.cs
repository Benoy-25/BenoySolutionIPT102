using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IVehicleService
    {
        IEnumerable<Vehicle> GetVehicles();

        IEnumerable<Vehicle> SearchVehicles(string keyword);

        void CreateVehicle(Vehicle vehicle);

        void EditVehicle(Vehicle vehicle);

        void RemoveVehicle(int id);
    }
}
