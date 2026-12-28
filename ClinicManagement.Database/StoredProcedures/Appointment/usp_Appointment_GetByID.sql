CREATE PROCEDURE [dbo].[usp_Appointment_GetByID]
	@AppointmentID INT
AS
BEGIN

    SET NOCOUNT ON;

    SELECT TOP 1 * FROM uv_Appointment
    WHERE AppointmentID = @AppointmentID;
END