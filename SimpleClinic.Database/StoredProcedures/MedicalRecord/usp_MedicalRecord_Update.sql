CREATE PROCEDURE [dbo].[usp_MedicalRecord_Update]
	@MedicalRecordID INT,
	@AppointmentID INT,
    @Description NVARCHAR(500),
    @Diagnosis NVARCHAR(500),
    @Notes NVARCHAR(500)
AS
BEGIN

	SET NOCOUNT ON;

	UPDATE MedicalRecord SET
	AppointmentID = @AppointmentID,
	Description = @Description,
	Diagnosis = @Diagnosis,
	Notes = @Notes

	WHERE MedicalRecordID = @MedicalRecordID 

END