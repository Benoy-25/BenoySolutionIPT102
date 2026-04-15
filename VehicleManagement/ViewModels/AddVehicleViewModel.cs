using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using VehicleManagement.Commands;
using System;

namespace VehicleManagement.ViewModels
{
    public class AddVehicleViewModel : BaseViewModel
    {
        private readonly IVehicleService _service;
        private readonly MainViewModel _mainViewModel;

        public string PlateNumber { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string VehicleType { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddVehicleViewModel(IVehicleService service, MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _mainViewModel.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var vehicle = new Vehicle
            {
                PlateNumber = PlateNumber,
                Model = Model,
                Color = Color,
                VehicleType = VehicleType
            };

            _service.CreateVehicle(vehicle);

            _mainViewModel.OpenHomeCommand.Execute(null);
        }
    }
}