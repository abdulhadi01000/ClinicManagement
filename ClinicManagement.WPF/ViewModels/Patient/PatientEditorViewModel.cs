using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.WPF.ViewModels.Person;
using ClinicManagement.DTO;

namespace ClinicManagement.WPF.ViewModels.Patient;

public partial class PatientEditorViewModel(IPatientBLL patientBLL, PersonSelectorViewModel personSelector) : ObservableObject
{
    private readonly IPatientBLL _patientBLL = patientBLL;
    public PersonSelectorViewModel PersonSelector { get; } = personSelector;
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
            await PersonSelector.LoadCountriesAsync(cancellationToken);
            if (patientID is > 0)
            {
                var patient = await _patientBLL.GetByIDAsync(patientID.Value, cancellationToken);
                if (patient is not null)
                {
                    PatientID = patient.PatientID;
                    IsActive = patient.IsActive;
                    PersonSelector.LoadExistingPerson(patient);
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

            var patient = new PatientDTO
            {
                PatientID = PatientID,
                IsActive = IsActive
            };

            PersonSelector.PersonForm.ApplyToDTO(patient);

            if (PatientID == 0)
            {
                int? newId = await _patientBLL.AddAsync(patient, cancellationToken);
                if (newId is > 0)
                {
                    PatientID = newId.Value;
                }
                else
                {
                    ErrorMessage = "Failed to add patient.";
                    return;
                }
            }
            else
            {
                bool updated = await _patientBLL.UpdateAsync(patient, cancellationToken);
                if (!updated)
                {
                    ErrorMessage = "Failed to update patient.";
                    return;
                }
            }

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