CREATE PROCEDURE [dbo].[usp_MedicalRecord_GetByID]
	@MedicalRecordID INT
AS
BEGIN

	SELECT TOP 1
		MedicalRecordID,
		AppointmentID,
		Description,
		Diagnosis,
		Notes 
	FROM MedicalRecord
	WHERE MedicalRecordID = @MedicalRecordID

END
