CREATE PROCEDURE [dbo].[usp_Appointment_ExistsByPatientID]
	@PatientID INT
AS
BEGIN
	SET NOCOUNT ON;

	If EXISTS (SELECT 1 FROM Appointment WHERE PatientID = @PatientID)
		SELECT CAST (1 AS BIT);
	ELSE
		SELECT CAST (0 AS BIT);
END