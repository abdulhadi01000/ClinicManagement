CREATE PROCEDURE [dbo].[usp_Patient_Update]
	@PatientID INT,
	@IsActive BIT
AS
BEGIN

	UPDATE Patient SET
	
		IsActive = @IsActive

	WHERE PatientID = @PatientID

END