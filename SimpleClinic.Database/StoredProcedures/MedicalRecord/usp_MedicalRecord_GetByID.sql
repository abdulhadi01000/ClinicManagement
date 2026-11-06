CREATE PROCEDURE [dbo].[usp_MedicalRecord_GetByID]
	@MedicalRecordID INT
AS
BEGIN
    SET NOCOUNT ON;

	SELECT TOP 1
		md.MedicalRecordID,
		md.AppointmentID,
		md.Description,
		md.Diagnosis,
		md.Notes,
		va.*
	FROM MedicalRecord md INNER JOIN uv_Appointment va 
	on md.AppointmentID = va.AppointmentID
	WHERE MedicalRecordID = @MedicalRecordID

END