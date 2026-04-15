using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface IVehicleRepository
    {
        IEnumerable<Vehicle> GetAllVehicles();

        IEnumerable<Vehicle> SearchVehicles(string keyword);

        void AddVehicle(Vehicle vehicle);

        void UpdateVehicle(Vehicle vehicle);

        void DeleteVehicle(int id);
    }
}