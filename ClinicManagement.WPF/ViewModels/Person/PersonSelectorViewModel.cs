using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.WPF.ViewModels.Person;

public enum enPersonSearchBy
{
    PersonID,
    NationalNo,
    //Phone
}

public partial class PersonSelectorViewModel(IPersonBLL personBLL, ICountryBLL countryBLL) : ObservableObject
{
    private readonly IPersonBLL _personBLL = personBLL;
    private readonly ICountryBLL _countryBLL = countryBLL;

    public PersonFormViewModel PersonForm { get; } = new();

    public Array SearchByOptions { get; } = Enum.GetValues<enPersonSearchBy>();

    [ObservableProperty] public partial enPersonSearchBy SelectedSearchBy { get; set; } = enPersonSearchBy.NationalNo;
    [ObservableProperty] public partial string SearchText { get; set; } = string.Empty;
    [ObservableProperty] public partial bool ShowSearchBar { get; set; } = true;

    [NotifyPropertyChangedFor(nameof(IsFormEditable))]
    [ObservableProperty] public partial bool IsPersonLocked { get; set; }
    
    
    public bool IsFormEditable => !IsPersonLocked;


    [ObservableProperty] public partial bool IsSearching { get; set; }


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSearchMessage))]
    public partial string? SearchMessage { get; set; }
    public bool HasSearchMessage => !string.IsNullOrWhiteSpace(SearchMessage);

    public int SelectedPersonID => PersonForm.PersonID;

    public async Task LoadCountriesAsync(CancellationToken cancellationToken = default)
    {
        var countries = await _countryBLL.GetAllAsync(cancellationToken);
        PersonForm.SetCountries(countries);
    }

    public void LoadExistingPerson(PersonDTO person)
    {
        ShowSearchBar = false;
        IsPersonLocked = false;
        SearchMessage = null;
        PersonForm.LoadFromDTO(person);
    }

    [RelayCommand]
    private async Task SearchPersonAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            SearchMessage = "Please enter a value to search.";
            return;
        }

        try
        {
            IsSearching = true;
            SearchMessage = null;

            PersonDTO? person = SelectedSearchBy switch
            {
                enPersonSearchBy.PersonID when int.TryParse(SearchText.Trim(), out int id)
                    => await _personBLL.GetByIDAsync(id, cancellationToken),
                enPersonSearchBy.NationalNo
                    => await _personBLL.GetByNationalNoAsync(SearchText.Trim(), cancellationToken),
                _ => null
            };

            if (person is not null)
            {
                PersonForm.LoadFromDTO(person);
                IsPersonLocked = true;
                SearchMessage = $"Person found (ID: {person.PersonID}).";
            }
            else
            {
                ResetForNewPerson();
                if (SelectedSearchBy == enPersonSearchBy.NationalNo)
                    PersonForm.NationalNo = SearchText.Trim();
                
                SearchMessage = "Person not found. Fill the form below to add a new person.";
            }
        }
        catch (Exception ex)
        {
            SearchMessage = ex.Message;
        }
        finally
        {
            IsSearching = false;
        }
    }

    [RelayCommand]
    private void UnlockPersonForEdit()
    {
        IsPersonLocked = false;
        SearchMessage = null;
    }

    [RelayCommand]
    private void ResetForNewPerson()
    {
        var countriesSnapshot = PersonForm.Countries.ToList();
        PersonForm.LoadFromDTO(new PersonDTO
        {
            BirthDate = DateTime.Today.AddYears(-25),
            Gender = PersonDTO.enGender.Male
        });
        PersonForm.SetCountries(countriesSnapshot);
        IsPersonLocked = false;
        SearchMessage = null;
    }
}