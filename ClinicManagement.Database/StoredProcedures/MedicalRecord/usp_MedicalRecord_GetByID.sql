CREATE PROCEDURE [dbo].[usp_MedicalRecord_GetByID]
	@MedicalRecordID INT
AS
BEGIN
    SET NOCOUNT ON;

	SELECT TOP 1 *
	FROM uv_MedicalRecord
	WHERE MedicalRecordID = @MedicalRecordID

END