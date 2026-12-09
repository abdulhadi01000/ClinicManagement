using SimpleClinic.WPF.ViewModels.Patient;

namespace SimpleClinic.WPF.ViewModels;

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
}