CREATE PROCEDURE [dbo].[usp_Appointment_ExistsByID]
	@AppointmentID INT
AS
BEGIN
	SET NOCOUNT ON;

	If EXISTS (SELECT 1 FROM Appointment WHERE AppointmentID = @AppointmentID)
		SELECT CAST (1 AS BIT);
	ELSE
		SELECT CAST (0 AS BIT);
END