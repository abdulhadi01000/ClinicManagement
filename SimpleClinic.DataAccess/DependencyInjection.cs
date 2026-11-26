using Microsoft.Extensions.DependencyInjection;
using SimpleClinic.DataAccess.Interfaces;

namespace SimpleClinic.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessServices(
            this IServiceCollection services,
            string? connectionString = null)
        {
            // Lookup & Reference Data
            services.AddScoped<ICountryDAL>(_ => new CountryDAL(connectionString));
            // services.AddScoped<ISpecializationDAL>(_ => new SpecializationDAL(connectionString));
            // services.AddScoped<IPaymentMethodDAL>(_ => new PaymentMethodDAL(connectionString));
            // services.AddScoped<IMedicationDAL>(_ => new MedicationDAL(connectionString));

            // Core Entities
            // services.AddScoped<IPersonDAL>(_ => new PersonDAL(connectionString));
            // services.AddScoped<IPatientDAL>(_ => new PatientDAL(connectionString));
            // services.AddScoped<IDoctorDAL>(_ => new DoctorDAL(connectionString));

            // Clinical & Financial Workflow
            // services.AddScoped<IAppointmentDAL>(_ => new AppointmentDAL(connectionString));
            // services.AddScoped<IMedicalRecordDAL>(_ => new MedicalRecordDAL(connectionString));
            // services.AddScoped<IPrescriptionDAL>(_ => new PrescriptionDAL(connectionString));
            // services.AddScoped<IPaymentDAL>(_ => new PaymentDAL(connectionString));

            return services;
        }
    }
}