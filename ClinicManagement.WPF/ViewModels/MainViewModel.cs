using ClinicManagement.WPF.ViewModels.Doctor;
using ClinicManagement.WPF.ViewModels.Patient;

namespace ClinicManagement.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty] public partial ObservableObject? CurrentViewModel { get; set; }

    public MainViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        ShowPatients();
    }

    [RelayCommand]
    private void ShowPatients()
    {
        var vm = _serviceProvider.GetRequiredService<PatientListViewModel>();
        CurrentViewModel = vm;
        _ = vm.LoadPatientsAsync();
    }

    [RelayCommand]
    private void ShowDoctors()
    {
        var vm = _serviceProvider.GetRequiredService<DoctorListViewModel>();
        CurrentViewModel = vm;
        _ = vm.LoadDoctorsAsync();
    }
}