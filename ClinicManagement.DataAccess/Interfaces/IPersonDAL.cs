using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IPersonDAL
    {
        Task<PersonDTO?> GetByIDAsync(int personID, CancellationToken cancellationToken = default);
        Task<PersonDTO?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default);
        Task<int?> AddAsync(PersonDTO person, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(PersonDTO person, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int personID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIDAsync(int personID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNationalNoAsync(string nationalNo, int? excludePersonID = null, CancellationToken cancellationToken = default);
    }
}