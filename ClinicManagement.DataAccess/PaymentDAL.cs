using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    public class PaymentDAL(string? connectionString = null) : IPaymentDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<int?> AddAsync(PaymentDTO payment, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Payment_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddPaymentParameters(cmd, payment);

            SqlParameter outID = new("@NewPaymentID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }

        public async Task<bool> UpdateAsync(PaymentDTO payment, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Payment_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = payment.PaymentID;
            AddPaymentParameters(cmd, payment);

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }
        
        public async Task<bool> UpdateStatusAsync(int paymentID, PaymentDTO.enStatus status, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Payment_UpdateStatus", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;
            cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)status;

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<PaymentDTO?> GetByIDAsync(int paymentID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Payment_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                PaymentOrdinals ord = GetPaymentOrdinals(reader);
                return MapReaderToPaymentDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<PaymentDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<PaymentDTO> paymentList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Payment_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            PaymentOrdinals ord = GetPaymentOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                paymentList.Add(MapReaderToPaymentDTO(reader, ord));
            }

            return paymentList;
        }


        #region Helper Methods for Mapping & Ordinals

        private static void AddPaymentParameters(SqlCommand cmd, PaymentDTO payment)
        {
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = payment.AppointmentID;
            cmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = payment.PaymentDate;
            cmd.Parameters.Add("@PaymentMethodID", SqlDbType.Int).Value = payment.PaymentMethodID;
            cmd.Parameters.Add("@AmountPaid", SqlDbType.Money).Value = payment.AmountPaid;
            cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)payment.Status;
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar).Value = (object?)payment.Notes ?? DBNull.Value;
        }

        private readonly record struct PaymentOrdinals
        (
            // Payment Base
            int PaymentIDOrd,
            int PaymentDateOrd,
            int AmountPaidOrd,
            int NotesOrd,
            int PaymentStatusOrd,

            // Payment Method
            int PaymentMethodIDOrd,
            int MethodNameOrd,

            // Appointment Base
            int AppointmentIDOrd,
            int AppointmentStatusOrd,
            int AppointmentDateTimeOrd,

            // Doctor Data
            int DoctorIDOrd,
            int DoctorIsActiveOrd,
            int SpecializationIDOrd,
            int SpecializationNameOrd,
            int DoctorPersonIDOrd,
            int DoctorFirstNameOrd,
            int DoctorSecondNameOrd,
            int DoctorLastNameOrd,
            int DoctorNationalNoOrd,
            int DoctorBirthDateOrd,
            int DoctorGenderOrd,
            int DoctorPhoneOrd,
            int DoctorEmailOrd,
            int DoctorAddressOrd,
            int DoctorCountryIDOrd,
            int DoctorCountryNameOrd,

            // Patient Data
            int PatientIDOrd,
            int PatientIsActiveOrd,
            int PatientPersonIDOrd,
            int PatientFirstNameOrd,
            int PatientSecondNameOrd,
            int PatientLastNameOrd,
            int PatientNationalNoOrd,
            int PatientBirthDateOrd,
            int PatientGenderOrd,
            int PatientPhoneOrd,
            int PatientEmailOrd,
            int PatientAddressOrd,
            int PatientCountryIDOrd,
            int PatientCountryNameOrd
        );

        private static PaymentOrdinals GetPaymentOrdinals(SqlDataReader reader)
        {
            return new PaymentOrdinals
            (
                PaymentIDOrd: reader.GetOrdinal("PaymentID"),
                PaymentDateOrd: reader.GetOrdinal("PaymentDate"),
                AmountPaidOrd: reader.GetOrdinal("AmountPaid"),
                NotesOrd: reader.GetOrdinal("Notes"),
                PaymentStatusOrd: reader.GetOrdinal("PaymentStatus"),

                PaymentMethodIDOrd: reader.GetOrdinal("PaymentMethodID"),
                MethodNameOrd: reader.GetOrdinal("PaymentMethodName"),

                AppointmentIDOrd: reader.GetOrdinal("AppointmentID"),
                AppointmentStatusOrd: reader.GetOrdinal("AppointmentStatus"),
                AppointmentDateTimeOrd: reader.GetOrdinal("AppointmentDateTime"),

                DoctorIDOrd: reader.GetOrdinal("DoctorID"),
                DoctorIsActiveOrd: reader.GetOrdinal("DoctorIsActive"),
                SpecializationIDOrd: reader.GetOrdinal("SpecializationID"),
                SpecializationNameOrd: reader.GetOrdinal("SpecializationName"),
                DoctorPersonIDOrd: reader.GetOrdinal("DoctorPersonID"),
                DoctorFirstNameOrd: reader.GetOrdinal("DoctorFirstName"),
                DoctorSecondNameOrd: reader.GetOrdinal("DoctorSecondName"),
                DoctorLastNameOrd: reader.GetOrdinal("DoctorLastName"),
                DoctorNationalNoOrd: reader.GetOrdinal("DoctorNationalNo"),
                DoctorBirthDateOrd: reader.GetOrdinal("DoctorBirthDate"),
                DoctorGenderOrd: reader.GetOrdinal("DoctorGender"),
                DoctorPhoneOrd: reader.GetOrdinal("DoctorPhone"),
                DoctorEmailOrd: reader.GetOrdinal("DoctorEmail"),
                DoctorAddressOrd: reader.GetOrdinal("DoctorAddress"),
                DoctorCountryIDOrd: reader.GetOrdinal("DoctorCountryID"),
                DoctorCountryNameOrd: reader.GetOrdinal("DoctorCountryName"),

                PatientIDOrd: reader.GetOrdinal("PatientID"),
                PatientIsActiveOrd: reader.GetOrdinal("PatientIsActive"),
                PatientPersonIDOrd: reader.GetOrdinal("PatientPersonID"),
                PatientFirstNameOrd: reader.GetOrdinal("PatientFirstName"),
                PatientSecondNameOrd: reader.GetOrdinal("PatientSecondName"),
                PatientLastNameOrd: reader.GetOrdinal("PatientLastName"),
                PatientNationalNoOrd: reader.GetOrdinal("PatientNationalNo"),
                PatientBirthDateOrd: reader.GetOrdinal("PatientBirthDate"),
                PatientGenderOrd: reader.GetOrdinal("PatientGender"),
                PatientPhoneOrd: reader.GetOrdinal("PatientPhone"),
                PatientEmailOrd: reader.GetOrdinal("PatientEmail"),
                PatientAddressOrd: reader.GetOrdinal("PatientAddress"),
                PatientCountryIDOrd: reader.GetOrdinal("PatientCountryID"),
                PatientCountryNameOrd: reader.GetOrdinal("PatientCountryName")
            );
        }

        private static PaymentDTO MapReaderToPaymentDTO(SqlDataReader reader, PaymentOrdinals ord)
        {
            int docCountryID = reader.GetInt32(ord.DoctorCountryIDOrd);
            int specializationID = reader.GetInt32(ord.SpecializationIDOrd);
            int patCountryID = reader.GetInt32(ord.PatientCountryIDOrd);

            int doctorID = reader.GetInt32(ord.DoctorIDOrd);
            int patientID = reader.GetInt32(ord.PatientIDOrd);
            int appointmentID = reader.GetInt32(ord.AppointmentIDOrd);
            int paymentMethodID = reader.GetInt32(ord.PaymentMethodIDOrd);

            return new PaymentDTO
            {
                PaymentID = reader.GetInt32(ord.PaymentIDOrd),
                AppointmentID = appointmentID,
                PaymentMethodID = paymentMethodID,
                PaymentDate = reader.GetDateTime(ord.PaymentDateOrd),
                AmountPaid = reader.GetDecimal(ord.AmountPaidOrd),
                Notes = reader.IsDBNull(ord.NotesOrd) ? null : reader.GetString(ord.NotesOrd),
                Status = (PaymentDTO.enStatus)reader.GetInt32(ord.PaymentStatusOrd),
                PaymentMethod = new PaymentMethodDTO
                {
                    PaymentMethodID = paymentMethodID,
                    MethodName = reader.GetString(ord.MethodNameOrd)
                },

                Appointment = new AppointmentDTO
                {
                    AppointmentID = appointmentID,
                    DoctorID = doctorID,
                    PatientID = patientID,
                    AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTimeOrd),
                    Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.AppointmentStatusOrd),

                    Doctor = new DoctorDTO
                    {
                        DoctorID = doctorID,
                        PersonID = reader.GetInt32(ord.DoctorPersonIDOrd),
                        FirstName = reader.GetString(ord.DoctorFirstNameOrd),
                        SecondName = reader.GetString(ord.DoctorSecondNameOrd),
                        LastName = reader.GetString(ord.DoctorLastNameOrd),
                        NationalNo = reader.GetString(ord.DoctorNationalNoOrd),
                        CountryID = docCountryID,
                        Country = new CountryDTO
                        {
                            CountryID = docCountryID,
                            CountryName = reader.GetString(ord.DoctorCountryNameOrd)
                        },
                        BirthDate = reader.GetDateTime(ord.DoctorBirthDateOrd),
                        Gender = (PersonDTO.enGender)reader.GetByte(ord.DoctorGenderOrd),
                        Phone = reader.GetString(ord.DoctorPhoneOrd),
                        Email = reader.IsDBNull(ord.DoctorEmailOrd) ? null : reader.GetString(ord.DoctorEmailOrd),
                        Address = reader.IsDBNull(ord.DoctorAddressOrd) ? null : reader.GetString(ord.DoctorAddressOrd),
                        IsActive = reader.GetBoolean(ord.DoctorIsActiveOrd),
                        SpecializationID = specializationID,
                        Specialization = new SpecializationDTO
                        {
                            SpecializationID = specializationID,
                            SpecializationName = reader.GetString(ord.SpecializationNameOrd)
                        }
                    },

                    Patient = new PatientDTO
                    {
                        PatientID = patientID,
                        PersonID = reader.GetInt32(ord.PatientPersonIDOrd),
                        FirstName = reader.GetString(ord.PatientFirstNameOrd),
                        SecondName = reader.GetString(ord.PatientSecondNameOrd),
                        LastName = reader.GetString(ord.PatientLastNameOrd),
                        NationalNo = reader.GetString(ord.PatientNationalNoOrd),
                        CountryID = patCountryID,
                        Country = new CountryDTO
                        {
                            CountryID = patCountryID,
                            CountryName = reader.GetString(ord.PatientCountryNameOrd)
                        },
                        BirthDate = reader.GetDateTime(ord.PatientBirthDateOrd),
                        Gender = (PersonDTO.enGender)reader.GetByte(ord.PatientGenderOrd),
                        Phone = reader.GetString(ord.PatientPhoneOrd),
                        Email = reader.IsDBNull(ord.PatientEmailOrd) ? null : reader.GetString(ord.PatientEmailOrd),
                        Address = reader.IsDBNull(ord.PatientAddressOrd) ? null : reader.GetString(ord.PatientAddressOrd),
                        IsActive = reader.GetBoolean(ord.PatientIsActiveOrd)
                    }
                }
            };
        }

        #endregion
    }
}