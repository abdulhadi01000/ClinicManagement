using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DTO;
using ClinicManagement.WPF.Views.Patient;


namespace ClinicManagement.WPF.ViewModels.Patient;

public partial class PatientListViewModel(
    IPatientBLL patientBLL,
    IServiceProvider serviceProvider) : ObservableObject
{
    private readonly IPatientBLL _patientBLL = patientBLL;
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public ObservableCollection<PatientDTO> Patients { get; } = [];

    [ObservableProperty] public partial PatientDTO? SelectedPatient { get; set; }
    [ObservableProperty] public partial bool? IsActiveFilter { get; set; } = true;
    [ObservableProperty] public partial int CurrentPage { get; set; } = 1;
    [ObservableProperty] public partial int PageSize { get; set; } = 10;
    [ObservableProperty] public partial bool IsLoading { get; set; }
    [ObservableProperty] public partial string? StatusMessage { get; set; }

    [RelayCommand]
    public async Task LoadPatientsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            IsLoading = true;
            StatusMessage = null;

            int offset = (CurrentPage - 1) * PageSize;
            var list = await _patientBLL.GetAllAsync(IsActiveFilter, PageSize, offset, cancellationToken);

            Patients.Clear();
            foreach (var item in list)
                Patients.Add(item);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddPatientAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var editorVM = scope.ServiceProvider.GetRequiredService<PatientEditorViewModel>();
        await editorVM.InitializeAsync(cancellationToken: cancellationToken);

        var window = new PatientEditorWindow(editorVM)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await LoadPatientsAsync(cancellationToken);
    }

    [RelayCommand]
    private async Task EditPatientAsync(PatientDTO? patient, CancellationToken cancellationToken)
    {
        if (patient is null) return;

        using var scope = _serviceProvider.CreateScope();
        var editorVM = scope.ServiceProvider.GetRequiredService<PatientEditorViewModel>();
        await editorVM.InitializeAsync(patient.PatientID, cancellationToken);

        var window = new PatientEditorWindow(editorVM)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await LoadPatientsAsync(cancellationToken);
    }

    [RelayCommand]
    private async Task DeletePatientAsync(PatientDTO? patient)
    {
        if (patient is null) return;

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete patient '{patient.FullName}'?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            if (await _patientBLL.DeleteAsync(patient.PatientID))
                Patients.Remove(patient);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task NextPageAsync()
    {
        if (Patients.Count < PageSize) return;
        CurrentPage++;
        await LoadPatientsAsync();
    }

    [RelayCommand]
    private async Task PreviousPageAsync()
    {
        if (CurrentPage <= 1) return;
        CurrentPage--;
        await LoadPatientsAsync();
    }

    partial void OnIsActiveFilterChanged(bool? value)
    {
        CurrentPage = 1;
        _ = LoadPatientsAsync();
    }
}