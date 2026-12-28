CREATE PROCEDURE [dbo].[usp_Patient_Delete]
	@PatientID int
AS
BEGIN
	SET NOCOUNT ON;

	Update Patient SET
		IsActive = 0

	where PatientID = @PatientID
END