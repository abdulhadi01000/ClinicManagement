CREATE VIEW [dbo].[uv_MedicalRecord]
AS
	SELECT
		md.MedicalRecordID,
		md.Description,
		md.Diagnosis,
		md.Notes,
		va.*
	FROM MedicalRecord md INNER JOIN uv_Appointment va 
	on md.AppointmentID = va.AppointmentID