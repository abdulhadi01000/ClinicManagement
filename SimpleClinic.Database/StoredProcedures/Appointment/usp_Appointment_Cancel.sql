CREATE PROCEDURE [dbo].[usp_Appointment_Cancel]
	@AppointmentID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Appointment
    SET Status = 4 -- 4: Cancelled
    WHERE AppointmentID = @AppointmentID;
END