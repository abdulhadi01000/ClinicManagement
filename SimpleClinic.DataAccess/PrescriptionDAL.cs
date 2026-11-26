using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class PrescriptionDAL
    {
        public static async Task<int> AddPrescriptionAsync(PrescriptionDTO p)
        {
            int newPrescriptionID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Prescriptions_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MedicalRecordID", p.MedicalRecordID);
                    cmd.Parameters.AddWithValue("@MedicationID", p.MedicationID);
                    cmd.Parameters.AddWithValue("@Dosage", (object?)p.Dosage ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Frequency", (object?)p.Frequency ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@StartDate", p.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", p.EndDate);
                    cmd.Parameters.AddWithValue("@SpecialInstructions", (object?)p.SpecialInstructions ?? DBNull.Value);

                    SqlParameter outID = new SqlParameter("@NewPrescriptionID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outID);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    if (outID.Value != DBNull.Value)
                    {
                        newPrescriptionID = Convert.ToInt32(outID.Value);
                    }
                }
            }

            return newPrescriptionID;
        }

        public static async Task<bool> UpdatePrescriptionAsync(PrescriptionDTO p)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Prescriptions_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PrescriptionID", p.PrescriptionID);
                    cmd.Parameters.AddWithValue("@MedicalRecordID", p.MedicalRecordID);
                    cmd.Parameters.AddWithValue("@MedicationID", p.MedicationID);
                    cmd.Parameters.AddWithValue("@Dosage", (object?)p.Dosage ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Frequency", (object?)p.Frequency ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@StartDate", p.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", p.EndDate);
                    cmd.Parameters.AddWithValue("@SpecialInstructions", (object?)p.SpecialInstructions ?? DBNull.Value);

                    await conn.OpenAsync();
                    rowAffected = await cmd.ExecuteNonQueryAsync();
                }
            }

            return rowAffected > 0;
        }

        public static async Task<PrescriptionDTO?> GetPrescriptionDataByIDAsync(int prescriptionID)
        {
            PrescriptionDTO? p = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Prescriptions_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PrescriptionID", prescriptionID);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetPrescriptionOrdinals(reader);

                        if (await reader.ReadAsync())
                        {
                            p = MapReaderToPrescriptionDTO(reader, ordinals);
                        }
                    }
                }
            }

            return p;
        }

        public static async Task<List<PrescriptionDTO>> GetAllPrescriptionDataAsync(int pageSize = 10, int offset = 0)
        {
            List<PrescriptionDTO> prescriptionList = new List<PrescriptionDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Prescriptions_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetPrescriptionOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            prescriptionList.Add(MapReaderToPrescriptionDTO(reader, ordinals));
                        }
                    }
                }
            }

            return prescriptionList;
        }

        public static async Task<bool> ExistsAsync(int medicalRecordID, int medicationID, int? excludePrescriptionID = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Prescriptions_ExistsByMedicalRecordAndMedication", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;
                cmd.Parameters.Add("@MedicationID", SqlDbType.Int).Value = medicationID;
                cmd.Parameters.Add("@ExcludePrescriptionID", SqlDbType.Int).Value = (object?)excludePrescriptionID ?? DBNull.Value;

                await conn.OpenAsync();
                object? result = await cmd.ExecuteScalarAsync();
                return result != null && Convert.ToBoolean(result);
            }
        }

        #region Helper Methods for Mapping & Ordinals

        private class PrescriptionOrdinals
        {
            // Prescription Data
            public int PrescriptionID { get; set; }
            public int Dosage { get; set; }
            public int Frequency { get; set; }
            public int StartDate { get; set; }
            public int EndDate { get; set; }
            public int SpecialInstructions { get; set; }

            // Medication Data
            public int MedicationIDOrd { get; set; }
            public int MedicationNameOrd { get; set; }
            public int CategoryOrd { get; set; }
            public int DosageFormOrd { get; set; }
            public int StrengthOrd { get; set; }
            public int ManufacturerOrd { get; set; }
            public int IndicationOrd { get; set; }

            // MedicalRecord Data
            public int MedicalRecordID { get; set; }
            public int Description { get; set; }
            public int Diagnosis { get; set; }
            public int Notes { get; set; }

            // Appointment Data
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

        private static PrescriptionOrdinals GetPrescriptionOrdinals(SqlDataReader reader)
        {
            return new PrescriptionOrdinals
            {
                // Prescription Base Data
                PrescriptionID = reader.GetOrdinal("PrescriptionID"),
                Dosage = reader.GetOrdinal("Dosage"),
                Frequency = reader.GetOrdinal("Frequency"),
                StartDate = reader.GetOrdinal("StartDate"),
                EndDate = reader.GetOrdinal("EndDate"),
                SpecialInstructions = reader.GetOrdinal("SpecialInstructions"),

                // Medication Data
                MedicationIDOrd = reader.GetOrdinal("MedicationID"),
                MedicationNameOrd = reader.GetOrdinal("MedicationName"),
                CategoryOrd = reader.GetOrdinal("Category"),
                DosageFormOrd = reader.GetOrdinal("DosageForm"),
                StrengthOrd = reader.GetOrdinal("Strength"),
                ManufacturerOrd = reader.GetOrdinal("Manufacturer"),
                IndicationOrd = reader.GetOrdinal("Indication"),

                // MedicalRecord Data
                MedicalRecordID = reader.GetOrdinal("MedicalRecordID"),
                Description = reader.GetOrdinal("Description"),
                Diagnosis = reader.GetOrdinal("Diagnosis"),
                Notes = reader.GetOrdinal("Notes"),

                // Appointment Data
                AppointmentID = reader.GetOrdinal("AppointmentID"),
                AppointmentStatus = reader.GetOrdinal("Status"),
                AppointmentDateTime = reader.GetOrdinal("AppointmentDateTime"),

                // Doctor Data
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

                // Patient Data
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

        private static PrescriptionDTO MapReaderToPrescriptionDTO(SqlDataReader reader, PrescriptionOrdinals ord)
        {
            int medicalRecordID = reader.GetInt32(ord.MedicalRecordID);
            int medicationID = reader.GetInt32(ord.MedicationIDOrd);
            int appointmentID = reader.GetInt32(ord.AppointmentID);

            int doctorID = reader.GetInt32(ord.DoctorID);
            int docCountryID = reader.GetInt32(ord.DoctorCountryID);
            int specializationID = reader.GetInt32(ord.SpecializationID);

            int patientID = reader.GetInt32(ord.PatientID);
            int patCountryID = reader.GetInt32(ord.PatientCountryID);

            return new PrescriptionDTO
            {
                PrescriptionID = reader.GetInt32(ord.PrescriptionID),
                Dosage = reader.IsDBNull(ord.Dosage) ? null : reader.GetString(ord.Dosage),
                Frequency = reader.IsDBNull(ord.Frequency) ? null : reader.GetString(ord.Frequency),
                StartDate = reader.GetDateTime(ord.StartDate),
                EndDate = reader.GetDateTime(ord.EndDate),
                SpecialInstructions = reader.IsDBNull(ord.SpecialInstructions) ? null : reader.GetString(ord.SpecialInstructions),

                MedicationID = medicationID,
                Medication = new MedicationDTO
                {
                    MedicationID = reader.GetInt32(ord.MedicationIDOrd),
                    MedicationName = reader.GetString(ord.MedicationNameOrd),
                    Category = reader.IsDBNull(ord.CategoryOrd) ? null : reader.GetString(ord.CategoryOrd),
                    DosageForm = reader.IsDBNull(ord.DosageFormOrd) ? null : reader.GetString(ord.DosageFormOrd),
                    Strength = reader.IsDBNull(ord.StrengthOrd) ? null : reader.GetString(ord.StrengthOrd),
                    Manufacturer = reader.IsDBNull(ord.ManufacturerOrd) ? null : reader.GetString(ord.ManufacturerOrd),
                    Indication = reader.IsDBNull(ord.IndicationOrd) ? null : reader.GetString(ord.IndicationOrd)
                },

                MedicalRecordID = medicalRecordID,
                MedicalRecord = new MedicalRecordDTO
                {
                    MedicalRecordID = medicalRecordID,
                    Description = reader.IsDBNull(ord.Description) ? null : reader.GetString(ord.Description),
                    Diagnosis = reader.IsDBNull(ord.Diagnosis) ? null : reader.GetString(ord.Diagnosis),
                    Notes = reader.IsDBNull(ord.Notes) ? null : reader.GetString(ord.Notes),

                    AppointmentID = appointmentID,
                    Appointment = new AppointmentDTO
                    {
                        AppointmentID = appointmentID,
                        AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTime),
                        Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.AppointmentStatus),
                        DoctorID = doctorID,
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

                        PatientID = patientID,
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
                }
            };
        }

        #endregion
    }
}