using Microsoft.Extensions.DependencyInjection;
using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess;

namespace ClinicManagement.BusinessLogic
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicServices(this IServiceCollection services)
        {
            services.AddDataAccessServices();

            services.AddScoped<ICountryBLL, CountryBLL>();
            services.AddScoped<ISpecializationBLL, SpecializationBLL>();
            services.AddScoped<IPaymentMethodBLL, PaymentMethodBLL>();
            services.AddScoped<IMedicationBLL, MedicationBLL>();
            services.AddScoped<IPersonBLL, PersonBLL>();
            services.AddScoped<IPatientBLL, PatientBLL>();
            services.AddScoped<IDoctorBLL, DoctorBLL>();
            services.AddScoped<IAppointmentBLL, AppointmentBLL>();
            services.AddScoped<IMedicalRecordBLL, MedicalRecordBLL>();
            services.AddScoped<IPrescriptionBLL, PrescriptionBLL>();
            services.AddScoped<IPaymentBLL, PaymentBLL>();

            return services;
        }
    }
}