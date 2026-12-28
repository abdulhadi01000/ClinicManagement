using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class PrescriptionDAL(string? connectionString = null) : IPrescriptionDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<int?> AddAsync(PrescriptionDTO prescription, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Prescriptions_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddPrescriptionParameters(cmd, prescription);

            SqlParameter outID = new("@NewPrescriptionID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }

        public async Task<bool> UpdateAsync(PrescriptionDTO prescription, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Prescriptions_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = prescription.PrescriptionID;
            AddPrescriptionParameters(cmd, prescription);

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<PrescriptionDTO?> GetByIDAsync(int prescriptionID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Prescriptions_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PrescriptionID", SqlDbType.Int).Value = prescriptionID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                PrescriptionOrdinals ord = GetPrescriptionOrdinals(reader);
                return MapReaderToPrescriptionDTO(reader, ord);
            }

            return null;
        }


        public async Task<List<PrescriptionDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<PrescriptionDTO> prescriptionList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Prescriptions_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            PrescriptionOrdinals ord = GetPrescriptionOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                prescriptionList.Add(MapReaderToPrescriptionDTO(reader, ord));
            }

            return prescriptionList;
        }

        public async Task<bool> ExistsAsync(int medicalRecordID, int medicationID, int? excludePrescriptionID = null, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Prescriptions_ExistsByMedicalRecordAndMedication", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;
            cmd.Parameters.Add("@MedicationID", SqlDbType.Int).Value = medicationID;
            cmd.Parameters.Add("@ExcludePrescriptionID", SqlDbType.Int).Value = (object?)excludePrescriptionID ?? DBNull.Value;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        #region Helper Methods for Mapping & Ordinals

        private static void AddPrescriptionParameters(SqlCommand cmd, PrescriptionDTO p)
        {
            cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = p.MedicalRecordID;
            cmd.Parameters.Add("@MedicationID", SqlDbType.Int).Value = p.MedicationID;
            cmd.Parameters.Add("@Dosage", SqlDbType.NVarChar, PrescriptionDTO.MaxDosageLength).Value = (object?)p.Dosage ?? DBNull.Value;
            cmd.Parameters.Add("@Frequency", SqlDbType.NVarChar, PrescriptionDTO.MaxFrequencyLength).Value = (object?)p.Frequency ?? DBNull.Value;
            cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = p.StartDate;
            cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = p.EndDate;
            cmd.Parameters.Add("@SpecialInstructions", SqlDbType.NVarChar, PrescriptionDTO.MaxSpecialInstructionsLength).Value = (object?)p.SpecialInstructions ?? DBNull.Value;
        }

        private readonly record struct PrescriptionOrdinals(
            // Prescription Data
            int PrescriptionIDOrd,
            int DosageOrd,
            int FrequencyOrd,
            int StartDateOrd,
            int EndDateOrd,
            int SpecialInstructionsOrd,

            // Medication Data
            int MedicationIDOrd,
            int MedicationNameOrd,
            int CategoryOrd,
            int DosageFormOrd,
            int StrengthOrd,
            int ManufacturerOrd,
            int IndicationOrd,

            // MedicalRecord Data
            int MedicalRecordIDOrd,
            int DescriptionOrd,
            int DiagnosisOrd,
            int NotesOrd,

            // Appointment Data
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
            int PatientCountryNameOrd);

        private static PrescriptionOrdinals GetPrescriptionOrdinals(SqlDataReader reader)
        {
            return new PrescriptionOrdinals(
                // Prescription Base Data
                PrescriptionIDOrd: reader.GetOrdinal("PrescriptionID"),
                DosageOrd: reader.GetOrdinal("Dosage"),
                FrequencyOrd: reader.GetOrdinal("Frequency"),
                StartDateOrd: reader.GetOrdinal("StartDate"),
                EndDateOrd: reader.GetOrdinal("EndDate"),
                SpecialInstructionsOrd: reader.GetOrdinal("SpecialInstructions"),

                // Medication Data
                MedicationIDOrd: reader.GetOrdinal("MedicationID"),
                MedicationNameOrd: reader.GetOrdinal("MedicationName"),
                CategoryOrd: reader.GetOrdinal("Category"),
                DosageFormOrd: reader.GetOrdinal("DosageForm"),
                StrengthOrd: reader.GetOrdinal("Strength"),
                ManufacturerOrd: reader.GetOrdinal("Manufacturer"),
                IndicationOrd: reader.GetOrdinal("Indication"),

                // MedicalRecord Data
                MedicalRecordIDOrd: reader.GetOrdinal("MedicalRecordID"),
                DescriptionOrd: reader.GetOrdinal("Description"),
                DiagnosisOrd: reader.GetOrdinal("Diagnosis"),
                NotesOrd: reader.GetOrdinal("Notes"),

                // Appointment Data
                AppointmentIDOrd: reader.GetOrdinal("AppointmentID"),
                AppointmentStatusOrd: reader.GetOrdinal("Status"),
                AppointmentDateTimeOrd: reader.GetOrdinal("AppointmentDateTime"),

                // Doctor Data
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

                // Patient Data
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
                PatientCountryNameOrd: reader.GetOrdinal("PatientCountryName"));
        }

        private static PrescriptionDTO MapReaderToPrescriptionDTO(SqlDataReader reader, PrescriptionOrdinals ord)
        {
            int medicalRecordID = reader.GetInt32(ord.MedicalRecordIDOrd);
            int medicationID = reader.GetInt32(ord.MedicationIDOrd);
            int appointmentID = reader.GetInt32(ord.AppointmentIDOrd);

            int doctorID = reader.GetInt32(ord.DoctorIDOrd);
            int docCountryID = reader.GetInt32(ord.DoctorCountryIDOrd);
            int specializationID = reader.GetInt32(ord.SpecializationIDOrd);

            int patientID = reader.GetInt32(ord.PatientIDOrd);
            int patCountryID = reader.GetInt32(ord.PatientCountryIDOrd);

            return new PrescriptionDTO
            {
                PrescriptionID = reader.GetInt32(ord.PrescriptionIDOrd),
                Dosage = reader.IsDBNull(ord.DosageOrd) ? null : reader.GetString(ord.DosageOrd),
                Frequency = reader.IsDBNull(ord.FrequencyOrd) ? null : reader.GetString(ord.FrequencyOrd),
                StartDate = reader.GetDateTime(ord.StartDateOrd),
                EndDate = reader.GetDateTime(ord.EndDateOrd),
                SpecialInstructions = reader.IsDBNull(ord.SpecialInstructionsOrd) ? null : reader.GetString(ord.SpecialInstructionsOrd),

                MedicationID = medicationID,
                Medication = new MedicationDTO
                {
                    MedicationID = medicationID,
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
                    Description = reader.IsDBNull(ord.DescriptionOrd) ? null : reader.GetString(ord.DescriptionOrd),
                    Diagnosis = reader.IsDBNull(ord.DiagnosisOrd) ? null : reader.GetString(ord.DiagnosisOrd),
                    Notes = reader.IsDBNull(ord.NotesOrd) ? null : reader.GetString(ord.NotesOrd),

                    AppointmentID = appointmentID,
                    Appointment = new AppointmentDTO
                    {
                        AppointmentID = appointmentID,
                        AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTimeOrd),
                        Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.AppointmentStatusOrd),
                        DoctorID = doctorID,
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

                        PatientID = patientID,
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
                }
            };
        }

        #endregion
    }
}