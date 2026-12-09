CREATE PROCEDURE [dbo].[usp_Appointment_UpdateStatus]
    @AppointmentID INT,
    @Status INT
AS
BEGIN
    UPDATE dbo.Appointment
    SET Status = @Status
    WHERE AppointmentID = @AppointmentID;
END