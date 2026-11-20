using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class PaymentDAL
    {
        public static async Task<int> AddPaymentAsync(PaymentDTO payment)
        {
            int newPaymentID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Payment_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = payment.AppointmentID;
                    cmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = payment.PaymentDate;
                    cmd.Parameters.Add("@PaymentMethodID", SqlDbType.Int).Value = payment.PaymentMethodID;
                    cmd.Parameters.Add("@AmountPaid", SqlDbType.Money).Value = payment.AmountPaid;
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)payment.Status;
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar).Value = (object?)payment.Notes ?? DBNull.Value;

                    SqlParameter outID = new SqlParameter("@NewPaymentID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outID);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    if (outID.Value != DBNull.Value)
                    {
                        newPaymentID = Convert.ToInt32(outID.Value);
                    }
                }
            }
            return newPaymentID;
        }

        public static async Task<bool> UpdatePaymentAsync(PaymentDTO payment)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Payment_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = payment.PaymentID;
                    cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = payment.AppointmentID;
                    cmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = payment.PaymentDate;
                    cmd.Parameters.Add("@PaymentMethodID", SqlDbType.Int).Value = payment.PaymentMethodID;
                    cmd.Parameters.Add("@AmountPaid", SqlDbType.Money).Value = payment.AmountPaid;
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)payment.Status;
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar).Value = (object?)payment.Notes ?? DBNull.Value;


                    await conn.OpenAsync();
                    rowsAffected = await cmd.ExecuteNonQueryAsync();
                }
            }
            return rowsAffected > 0;
        }

        public static async Task<PaymentDTO?> GetPaymentByIDAsync(int paymentID)
        {
            PaymentDTO? payment = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Payment_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PaymentID", paymentID);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var ordinals = GetPaymentOrdinals(reader);
                            payment = MapReaderToPaymentDTO(reader, ordinals);
                        }
                    }
                }
            }
            return payment;
        }

        public static async Task<List<PaymentDTO>> GetAllPaymentsAsync(int pageSize = 10, int offset = 0)
        {
            List<PaymentDTO> paymentList = new List<PaymentDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Payment_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!reader.HasRows)
                            return new List<PaymentDTO>();

                        var ordinals = GetPaymentOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            paymentList.Add(MapReaderToPaymentDTO(reader, ordinals));
                        }
                    }
                }
            }
            return paymentList;
        }

        public static async Task<bool> UpdatePaymentStatusAsync(int paymentID, int status)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Payment_UpdateStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)status;

                await conn.OpenAsync();
                int rowAffected = await cmd.ExecuteNonQueryAsync();

                return rowAffected > 0;
            }
        }

        #region Helper Methods for Mapping & Ordinals

        private class PaymentOrdinals
        {
            // Payment Base
            public int PaymentID { get; set; }
            public int PaymentDate { get; set; }
            public int AmountPaid { get; set; }
            public int Notes { get; set; }
            public int PaymentStatus { get; set; }

            // Payment Method
            public int PaymentMethodID { get; set; }
            public int MethodName { get; set; }

            // Appointment Base
            public int AppointmentID { get; set; }
            public int AppointmentStatus { get; set; }
            public int AppointmentDateTime { get; set; }

            // Doctor Data
            public int DoctorID { get; set; }
            public int DoctorIsActive { get; set; }
            public int SpecializationID { get; set; }
            public int SpecializationName { get; set; }
            public int DoctorPersonID { get; set; }
            public int DoctorFirstName { get; set; }
            public int DoctorSecondName { get; set; }
            public int DoctorLastName { get; set; }
            public int DoctorNationalNo { get; set; }
            public int DoctorBirthDate { get; set; }
            public int DoctorGender { get; set; }
            public int DoctorPhone { get; set; }
            public int DoctorEmail { get; set; }
            public int DoctorAddress { get; set; }
            public int DoctorCountryID { get; set; }
            public int DoctorCountryName { get; set; }

            // Patient Data
            public int PatientID { get; set; }
            public int PatientIsActive { get; set; }
            public int PatientPersonID { get; set; }
            public int PatientFirstName { get; set; }
            public int PatientSecondName { get; set; }
            public int PatientLastName { get; set; }
            public int PatientNationalNo { get; set; }
            public int PatientBirthDate { get; set; }
            public int PatientGender { get; set; }
            public int PatientPhone { get; set; }
            public int PatientEmail { get; set; }
            public int PatientAddress { get; set; }
            public int PatientCountryID { get; set; }
            public int PatientCountryName { get; set; }
        }

        private static PaymentOrdinals GetPaymentOrdinals(SqlDataReader reader)
        {
            return new PaymentOrdinals
            {
                PaymentID = reader.GetOrdinal("PaymentID"),
                PaymentDate = reader.GetOrdinal("PaymentDate"),
                AmountPaid = reader.GetOrdinal("AmountPaid"),
                Notes = reader.GetOrdinal("Notes"),
                PaymentStatus = reader.GetOrdinal("PaymentStatus"),

                PaymentMethodID = reader.GetOrdinal("PaymentMethodID"),
                MethodName = reader.GetOrdinal("PaymentMethodName"),

                AppointmentID = reader.GetOrdinal("AppointmentID"),
                AppointmentStatus = reader.GetOrdinal("AppointmentStatus"),
                AppointmentDateTime = reader.GetOrdinal("AppointmentDateTime"),

                DoctorID = reader.GetOrdinal("DoctorID"),
                DoctorIsActive = reader.GetOrdinal("DoctorIsActive"),
                SpecializationID = reader.GetOrdinal("SpecializationID"),
                SpecializationName = reader.GetOrdinal("SpecializationName"),
                DoctorPersonID = reader.GetOrdinal("DoctorPersonID"),
                DoctorFirstName = reader.GetOrdinal("DoctorFirstName"),
                DoctorSecondName = reader.GetOrdinal("DoctorSecondName"),
                DoctorLastName = reader.GetOrdinal("DoctorLastName"),
                DoctorNationalNo = reader.GetOrdinal("DoctorNationalNo"),
                DoctorBirthDate = reader.GetOrdinal("DoctorBirthDate"),
                DoctorGender = reader.GetOrdinal("DoctorGender"),
                DoctorPhone = reader.GetOrdinal("DoctorPhone"),
                DoctorEmail = reader.GetOrdinal("DoctorEmail"),
                DoctorAddress = reader.GetOrdinal("DoctorAddress"),
                DoctorCountryID = reader.GetOrdinal("DoctorCountryID"),
                DoctorCountryName = reader.GetOrdinal("DoctorCountryName"),

                PatientID = reader.GetOrdinal("PatientID"),
                PatientIsActive = reader.GetOrdinal("PatientIsActive"),
                PatientPersonID = reader.GetOrdinal("PatientPersonID"),
                PatientFirstName = reader.GetOrdinal("PatientFirstName"),
                PatientSecondName = reader.GetOrdinal("PatientSecondName"),
                PatientLastName = reader.GetOrdinal("PatientLastName"),
                PatientNationalNo = reader.GetOrdinal("PatientNationalNo"),
                PatientBirthDate = reader.GetOrdinal("PatientBirthDate"),
                PatientGender = reader.GetOrdinal("PatientGender"),
                PatientPhone = reader.GetOrdinal("PatientPhone"),
                PatientEmail = reader.GetOrdinal("PatientEmail"),
                PatientAddress = reader.GetOrdinal("PatientAddress"),
                PatientCountryID = reader.GetOrdinal("PatientCountryID"),
                PatientCountryName = reader.GetOrdinal("PatientCountryName")
            };
        }

        private static PaymentDTO MapReaderToPaymentDTO(SqlDataReader reader, PaymentOrdinals ord)
        {
            int docCountryID = reader.GetInt32(ord.DoctorCountryID);
            int specializationID = reader.GetInt32(ord.SpecializationID);
            int patCountryID = reader.GetInt32(ord.PatientCountryID);

            int doctorID = reader.GetInt32(ord.DoctorID);
            int patientID = reader.GetInt32(ord.PatientID);
            int appointmentID = reader.GetInt32(ord.AppointmentID);
            int paymentMethodID = reader.GetInt32(ord.PaymentMethodID);

            return new PaymentDTO
            {
                PaymentID = reader.GetInt32(ord.PaymentID),
                AppointmentID = appointmentID,
                PaymentMethodID = paymentMethodID,
                PaymentDate = reader.GetDateTime(ord.PaymentDate),
                AmountPaid = reader.GetDecimal(ord.AmountPaid),
                Notes = reader.IsDBNull(ord.Notes) ? null : reader.GetString(ord.Notes),
                Status = (PaymentDTO.enStatus)reader.GetInt32(ord.PaymentStatus),
                PaymentMethod = new PaymentMethodDTO
                {
                    PaymentMethodID = paymentMethodID,
                    MethodName = reader.GetString(ord.MethodName)
                },

                Appointment = new AppointmentDTO
                {
                    AppointmentID = appointmentID,
                    DoctorID = doctorID,
                    PatientID = patientID,
                    AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTime),
                    Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.AppointmentStatus),

                    Doctor = new DoctorDTO
                    {
                        DoctorID = doctorID,
                        PersonID = reader.GetInt32(ord.DoctorPersonID),
                        FirstName = reader.GetString(ord.DoctorFirstName),
                        SecondName = reader.GetString(ord.DoctorSecondName),
                        LastName = reader.GetString(ord.DoctorLastName),
                        NationalNo = reader.GetString(ord.DoctorNationalNo),
                        CountryID = docCountryID,
                        Country = new CountryDTO
                        {
                            CountryID = docCountryID,
                            CountryName = reader.GetString(ord.DoctorCountryName)
                        },
                        BirthDate = reader.GetDateTime(ord.DoctorBirthDate),
                        Gender = (PersonDTO.enGender)reader.GetByte(ord.DoctorGender),
                        Phone = reader.GetString(ord.DoctorPhone),
                        Email = reader.IsDBNull(ord.DoctorEmail) ? null : reader.GetString(ord.DoctorEmail),
                        Address = reader.IsDBNull(ord.DoctorAddress) ? null : reader.GetString(ord.DoctorAddress),
                        IsActive = reader.GetBoolean(ord.DoctorIsActive),
                        SpecializationID = specializationID,
                        Specialization = new SpecializationDTO
                        {
                            SpecializationID = specializationID,
                            SpecializationName = reader.GetString(ord.SpecializationName)
                        }
                    },

                    Patient = new PatientDTO
                    {
                        PatientID = patientID,
                        PersonID = reader.GetInt32(ord.PatientPersonID),
                        FirstName = reader.GetString(ord.PatientFirstName),
                        SecondName = reader.GetString(ord.PatientSecondName),
                        LastName = reader.GetString(ord.PatientLastName),
                        NationalNo = reader.GetString(ord.PatientNationalNo),
                        CountryID = patCountryID,
                        Country = new CountryDTO
                        {
                            CountryID = patCountryID,
                            CountryName = reader.GetString(ord.PatientCountryName)
                        },
                        BirthDate = reader.GetDateTime(ord.PatientBirthDate),
                        Gender = (PersonDTO.enGender)reader.GetByte(ord.PatientGender),
                        Phone = reader.GetString(ord.PatientPhone),
                        Email = reader.IsDBNull(ord.PatientEmail) ? null : reader.GetString(ord.PatientEmail),
                        Address = reader.IsDBNull(ord.PatientAddress) ? null : reader.GetString(ord.PatientAddress),
                        IsActive = reader.GetBoolean(ord.PatientIsActive)
                    }
                }
            };
        }

        #endregion
    }
}