using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework.Services;
using VehicleManagement.Commands;

namespace VehicleManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddVehicleCommand { get; }

        private readonly IVehicleService _vehicleService;

        public MainViewModel(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddVehicleCommand = new RelayCommand(_ => OpenAddVehicle());

            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView = new HomeVehicleViewModel(_vehicleService, this);
        }

        private void OpenAddVehicle()
        {
            CurrentView = new AddVehicleViewModel(_vehicleService, this);
        }
    }
}
