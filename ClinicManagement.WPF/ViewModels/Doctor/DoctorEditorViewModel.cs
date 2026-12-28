using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.WPF.ViewModels.Person;
using ClinicManagement.DTO;

namespace ClinicManagement.WPF.ViewModels.Doctor;

public partial class DoctorEditorViewModel(IDoctorBLL doctorBLL,ISpecializationBLL specializationBLL, PersonSelectorViewModel personSelector) : ObservableObject
{
    private readonly IDoctorBLL _doctorBLL = doctorBLL;
    private readonly ISpecializationBLL _specializationBLL = specializationBLL;
    public PersonSelectorViewModel PersonSelector { get; } = personSelector;
    public event Action<bool>? RequestClose;


    public ObservableCollection<SpecializationDTO> Specializations { get; } = [];
    [ObservableProperty] public partial int DoctorID { get; set; }
    [ObservableProperty] public partial int SpecializationID { get; set; }
    [ObservableProperty] public partial bool IsActive { get; set; } = true;
    [ObservableProperty] public partial string? ErrorMessage { get; set; }
    [ObservableProperty] public partial bool IsBusy { get; set; }

    public void SetSpecializations(IEnumerable<SpecializationDTO> specializations)
    {
        Specializations.Clear();
        foreach (var specializ in specializations)
            Specializations.Add(specializ);
        
        if (SpecializationID == 0)
        {
            var specialization = Specializations.FirstOrDefault();
            if (specialization is not null)
                SpecializationID = specialization.SpecializationID;
        }
    }

    public async Task InitializeAsync(int? doctorID, CancellationToken cancellationToken = default)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;
            await PersonSelector.LoadCountriesAsync(cancellationToken);
            SetSpecializations(await _specializationBLL.GetAllAsync(cancellationToken));

            if (doctorID is > 0)
            {
                DoctorDTO? doctor = await _doctorBLL.GetByIDAsync(doctorID.Value, cancellationToken);
                if (doctor is not null)
                {
                    DoctorID = doctor.DoctorID;
                    SpecializationID = doctor.SpecializationID;
                    IsActive = doctor.IsActive;
                    PersonSelector.LoadExistingPerson(doctor);
                }
                else
                {
                    ErrorMessage = "Doctor record was not found.";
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

            DoctorDTO doctor = new()
            {
                DoctorID = DoctorID,
                SpecializationID = SpecializationID,
                IsActive = IsActive
            };

            PersonSelector.PersonForm.ApplyToDTO(doctor);

            if (DoctorID == 0)
            {
                int?newID = await _doctorBLL.AddAsync(doctor, cancellationToken);

                if (newID is > 0)
                {
                    DoctorID = newID.Value;
                }
                else
                {
                    ErrorMessage = "Failed to add doctor.";
                    return;
                }
            }
            else
            {
                bool updated = await _doctorBLL.UpdateAsync(doctor, cancellationToken);

                if (!updated)
                {
                    ErrorMessage = "Failed to update doctor.";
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