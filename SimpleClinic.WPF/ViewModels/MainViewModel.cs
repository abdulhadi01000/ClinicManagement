namespace SimpleClinic.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    [ObservableProperty]
    private string _activeSection = "Patients";

    public MainViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        NavigateToPatients();
    }

    [RelayCommand]
    private void NavigateToPatients()
    {
        ActiveSection = "Patients";
        CurrentViewModel = _serviceProvider.GetRequiredService<PatientsViewModel>();
    }
}