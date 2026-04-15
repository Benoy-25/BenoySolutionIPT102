using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly AppDbContext _context;

        public VehicleRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Vehicle> GetAllVehicles()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Vehicle>("GetAllVehicles",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Vehicle> SearchVehicles(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Vehicle>("SearchVehicles",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void AddVehicle(Vehicle vehicle)
        {
            using var connection = _context.CreateConnection();
            connection.Execute("AddVehicle",
                new
                {
                    vehicle.PlateNumber,
                    vehicle.Model,
                    vehicle.Color,
                    vehicle.VehicleType
                },
                commandType: CommandType.StoredProcedure);
        }

        public void UpdateVehicle(Vehicle vehicle)
        {
            using var connection = _context.CreateConnection();
            connection.Execute("UpdateVehicle",
                vehicle,
                commandType: CommandType.StoredProcedure);
        }

        public void DeleteVehicle(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute("DeleteVehicle",
                new { VehicleId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}