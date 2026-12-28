CREATE PROCEDURE [dbo].[usp_MedicalRecord_ExistsByID]
	@MedicalRecordID INT
AS
BEGIN
	SET NOCOUNT ON;

	IF EXISTS (SELECT 1 FROM MedicalRecord WHERE MedicalRecordID = @MedicalRecordID)
		SELECT CAST(1 AS BIT);
	ELSE
		SELECT CAST(0 AS BIT);
END