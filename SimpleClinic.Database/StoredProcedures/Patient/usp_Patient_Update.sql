CREATE PROCEDURE [dbo].[usp_Patient_Update]
	@PatientID INT,
	@IsActive BIT
AS
BEGIN

	SET NOCOUNT ON;

	UPDATE Patient SET
	
		IsActive = @IsActive

	WHERE PatientID = @PatientID

END