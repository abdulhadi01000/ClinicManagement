CREATE PROCEDURE [dbo].[usp_MedicalRecord_ExistsByAppointmentID]
	@AppointmentID INT
AS
BEGIN
	SET NOCOUNT ON;

	IF EXISTS (SELECT 1 FROM MedicalRecord WHERE AppointmentID = @AppointmentID)
		SELECT CAST(1 AS BIT);
	ELSE
		SELECT CAST(0 AS BIT);
END