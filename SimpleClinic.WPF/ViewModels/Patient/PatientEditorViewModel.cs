using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.WPF.ViewModels.Person;
using SimpleClinic.DTO;

namespace SimpleClinic.WPF.ViewModels.Patient;

public partial class PatientEditorViewModel(IPatientBLL patientBLL, ICountryBLL countryBLL) : ObservableObject
{
    private readonly IPatientBLL _patientBLL = patientBLL;
    private readonly ICountryBLL _countryBLL = countryBLL;
    public PersonFormViewModel PersonForm { get; } = new();
    public event Action<bool>? RequestClose;


    [ObservableProperty] public partial int PatientID { get; set; }
    [ObservableProperty] public partial bool IsActive { get; set; } = true;
    [ObservableProperty] public partial string? ErrorMessage { get; set; }
    [ObservableProperty] public partial bool IsBusy { get; set; }

    public async Task InitializeAsync(int? patientID = null, CancellationToken cancellationToken = default)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var countries = await _countryBLL.GetAllAsync(cancellationToken);
            PersonForm.SetCountries(countries);

            if (patientID is > 0)
            {
                var patient = await _patientBLL.GetByIDAsync(patientID.Value, cancellationToken);
                if (patient is not null)
                {
                    PatientID = patient.PatientID;
                    IsActive = patient.IsActive;
                    PersonForm.LoadFromDTO(patient);
                }
                else
                {
                    ErrorMessage = "Patient record was not found.";
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var dto = new PatientDTO
            {
                PatientID = PatientID,
                IsActive = IsActive
            };
            PersonForm.ApplyToDTO(dto);

            if (PatientID == 0)
                await _patientBLL.AddAsync(dto, cancellationToken);
            else
                await _patientBLL.UpdateAsync(dto, cancellationToken);

            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Cancel() => RequestClose?.Invoke(false);
}