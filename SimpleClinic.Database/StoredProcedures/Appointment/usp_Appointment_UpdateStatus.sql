CREATE PROCEDURE [dbo].[usp_Appointment_UpdateStatus]
    @AppointmentID INT,
    @Status INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Appointment
    SET Status = @Status
    WHERE AppointmentID = @AppointmentID;
END