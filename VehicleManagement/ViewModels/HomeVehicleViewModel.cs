using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using VehicleManagement.Commands;
using System.Collections.ObjectModel;

namespace VehicleManagement.ViewModels
{
    public class HomeVehicleViewModel : BaseViewModel
    {
        private readonly IVehicleService _service;
        private readonly MainViewModel _mainViewModel;

        public ObservableCollection<Vehicle> Vehicles { get; set; }

        public Vehicle SelectedVehicle { get; set; }

        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddVehicleCommand { get; }

        public HomeVehicleViewModel(IVehicleService service, MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;

            Vehicles = new ObservableCollection<Vehicle>(_service.GetVehicles());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddVehicleCommand = new RelayCommand(_ =>
                _mainViewModel.OpenAddVehicleCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchVehicles(SearchText);

            Vehicles.Clear();
            foreach (var vehicle in result)
                Vehicles.Add(vehicle);
        }

        private void Delete()
        {
            if (SelectedVehicle == null) return;

            _service.RemoveVehicle(SelectedVehicle.VehicleId);
            Vehicles.Remove(SelectedVehicle);
        }

        private void Update()
        {
            if (SelectedVehicle == null) return;

            _service.EditVehicle(SelectedVehicle);
        }
    }
}
