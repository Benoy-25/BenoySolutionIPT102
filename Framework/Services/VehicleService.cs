using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System;
using System.Collections.Generic;

namespace Framework.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _repository;

        public VehicleService(IVehicleRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Vehicle> GetVehicles()
            => _repository.GetAllVehicles();

        public IEnumerable<Vehicle> SearchVehicles(string keyword)
            => _repository.SearchVehicles(keyword);

        public void CreateVehicle(Vehicle vehicle)
        {
            if (string.IsNullOrWhiteSpace(vehicle.PlateNumber))
                throw new Exception("Plate Number is required.");

            _repository.AddVehicle(vehicle);
        }

        public void EditVehicle(Vehicle vehicle)
            => _repository.UpdateVehicle(vehicle);

        public void RemoveVehicle(int id)
            => _repository.DeleteVehicle(id);
    }
}