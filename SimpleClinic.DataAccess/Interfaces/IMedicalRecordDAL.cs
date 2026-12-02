namespace SimpleClinic.DataAccess.Interfaces
{
    public interface IMedicalRecordDAL
    {
        Task<bool> ExistsByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default);
    }
}