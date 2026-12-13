using SimpleClinic.DTO;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Windows.Controls;
using System.Windows.Data;

namespace SimpleClinic.WPF.ViewModels.Person;

public partial class PersonFormViewModel : ObservableObject
{
    public Array Genders { get; } = Enum.GetValues<PersonDTO.enGender>();
    public ObservableCollection<CountryDTO> Countries { get; } = [];

    [ObservableProperty] public partial int PersonID { get; set; }
    [ObservableProperty] public partial string FirstName { get; set; } = string.Empty;
    [ObservableProperty] public partial string SecondName { get; set; } = string.Empty;
    [ObservableProperty] public partial string LastName { get; set; } = string.Empty;
    [ObservableProperty] public partial string NationalNo { get; set; } = string.Empty;
    [ObservableProperty] public partial int CountryID { get; set; }
    [ObservableProperty] public partial DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-25);
    [ObservableProperty] public partial PersonDTO.enGender Gender { get; set; } = PersonDTO.enGender.Male;
    [ObservableProperty] public partial string Phone { get; set; } = string.Empty;
    [ObservableProperty] public partial string? Email { get; set; }
    [ObservableProperty] public partial string? Address { get; set; }

    public PersonFormViewModel()
    {
        CountriesView = CollectionViewSource.GetDefaultView(Countries);
        CountriesView.Filter = FilterCountries;
    }


    #region CountriesComboBoxFilter
    public ICollectionView CountriesView { get; }
    public bool IsNavigatingCountries { get; set; }
    [ObservableProperty] public partial string CountrySearchText { get; set; } = string.Empty;
    [ObservableProperty] public partial bool IsCountryDropDownOpen { get; set; }
    partial void OnCountrySearchTextChanged(string value)
    {
        if (IsNavigatingCountries) return;

        var selected = Countries.FirstOrDefault(c => c.CountryID == CountryID);
        if (selected is not null &&
            string.Equals(selected.CountryName, value, StringComparison.OrdinalIgnoreCase))
            return;

        CountriesView.Refresh();
        IsCountryDropDownOpen = true;
    }

    private bool FilterCountries(object obj)
    {
        if (obj is not CountryDTO country) return false;
        if (string.IsNullOrWhiteSpace(CountrySearchText)) return true;
        if (string.IsNullOrEmpty(country.CountryName)) return false;

        // If the text exactly matches the selected country, show everything
        var selected = Countries.FirstOrDefault(c => c.CountryID == CountryID);
        if (selected?.CountryName is not null &&
            string.Equals(selected.CountryName, CountrySearchText, StringComparison.OrdinalIgnoreCase))
            return true;

        return country.CountryName.Contains(CountrySearchText, StringComparison.OrdinalIgnoreCase);
    }

    partial void OnCountryIDChanged(int value)
    {
        var selected = Countries.FirstOrDefault(c => c.CountryID == value);
        if (selected?.CountryName is not null &&
            !string.Equals(CountrySearchText, selected.CountryName, StringComparison.OrdinalIgnoreCase))
        {
            CountrySearchText = selected.CountryName;
        }
    }

    public void SetCountries(IEnumerable<CountryDTO> countries)
    {
        Countries.Clear();
        foreach (var country in countries)
            Countries.Add(country);
        if (CountryID == 0)
        {
            var jordan = Countries.FirstOrDefault(c => string.Equals(c.CountryName, "Jordan", StringComparison.OrdinalIgnoreCase));
            if (jordan is not null)
                CountryID = jordan.CountryID;
        }
    }

    #endregion


    public void LoadFromDTO(PersonDTO dto)
    {
        PersonID = dto.PersonID;
        FirstName = dto.FirstName ?? string.Empty;
        SecondName = dto.SecondName ?? string.Empty;
        LastName = dto.LastName ?? string.Empty;
        NationalNo = dto.NationalNo ?? string.Empty;
        CountryID = dto.CountryID;
        BirthDate = dto.BirthDate;
        Gender = dto.Gender;
        Phone = dto.Phone ?? string.Empty;
        Email = dto.Email;
        Address = dto.Address;
    }

    public void ApplyToDTO(PersonDTO dto)
    {
        dto.PersonID = PersonID;
        dto.FirstName = FirstName;
        dto.SecondName = SecondName;
        dto.LastName = LastName;
        dto.NationalNo = NationalNo;
        dto.CountryID = CountryID;
        dto.BirthDate = BirthDate;
        dto.Gender = Gender;
        dto.Phone = Phone;
        dto.Email = Email;
        dto.Address = Address;
    }
}