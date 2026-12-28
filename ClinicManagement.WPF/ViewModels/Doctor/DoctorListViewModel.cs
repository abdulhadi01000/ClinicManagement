using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DTO;
using ClinicManagement.WPF.Views.Doctor;

namespace ClinicManagement.WPF.ViewModels.Doctor;

public partial class DoctorListViewModel(
    IDoctorBLL doctorBLL,
    IServiceProvider serviceProvider) : ObservableObject
{
    private readonly IDoctorBLL _doctorBLL = doctorBLL;
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public ObservableCollection<DoctorDTO> Doctors { get; } = [];

    [ObservableProperty] public partial DoctorDTO? Doctor { get; set; }
    [ObservableProperty] public partial bool? IsActiveFilter { get; set; } = true;
    [ObservableProperty] public partial int CurrentPage { get; set; } = 1;
    [ObservableProperty] public partial int PageSize { get; set; } = 10;
    [ObservableProperty] public partial bool IsLoading { get; set; }
    [ObservableProperty] public partial string? StatusMessage { get; set; }


    [RelayCommand]
    public async Task LoadDoctorsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            IsLoading = true;
            StatusMessage = null;

            int offset = (CurrentPage - 1) * PageSize;
            var list = await _doctorBLL.GetAllAsync(IsActiveFilter, PageSize, offset, cancellationToken);


            Doctors.Clear();
            foreach (var item in list)
                Doctors.Add(item);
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
    private async Task AddDoctorAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _serviceProvider.CreateScope();
        var editorVM = scope.ServiceProvider.GetRequiredService<DoctorEditorViewModel>();
        await editorVM.InitializeAsync(null, cancellationToken);

        var window = new DoctorEditorWindow(editorVM)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await LoadDoctorsAsync(cancellationToken);

    }

    [RelayCommand]
    private async Task EditDoctorAsync(DoctorDTO? doctor, CancellationToken cancellationToken = default)
    {
        if (doctor is null) return;

        using var scope = _serviceProvider.CreateScope();
        var editorVM = scope.ServiceProvider.GetRequiredService<DoctorEditorViewModel>();
        await editorVM.InitializeAsync(doctor.DoctorID, cancellationToken);

        var window = new DoctorEditorWindow(editorVM)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await LoadDoctorsAsync(cancellationToken);
    }

    [RelayCommand]
    private async Task DeleteDoctorAsync(DoctorDTO? doctor, CancellationToken cancellationToken = default)
    {
        if (doctor is null) return;

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete doctor '{doctor.FullName}'?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            StatusMessage = null;
            if (await _doctorBLL.DeleteAsync(doctor.DoctorID, cancellationToken))
                Doctors.Remove(doctor);
        }
        catch(Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task NextPageAsync(CancellationToken cancellationToken = default)
    {
        if (Doctors.Count < PageSize) return;
        CurrentPage++;
        await LoadDoctorsAsync(cancellationToken);
    }

    [RelayCommand]
    private async Task PreviousPageAsync(CancellationToken cancellationToken = default)
    {
        if (CurrentPage <= 1) return;
        CurrentPage--;
        await LoadDoctorsAsync(cancellationToken);
    }

    partial void OnIsActiveFilterChanged(bool? value)
    {
        CurrentPage = 1;
        _ = LoadDoctorsAsync();
    }

}
