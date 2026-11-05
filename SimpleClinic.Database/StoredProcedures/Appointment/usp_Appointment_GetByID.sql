CREATE PROCEDURE [dbo].[usp_Appointment_GetByID]
	@AppointmentID INT
AS
BEGIN

    SET NOCOUNT ON;

    SELECT TOP 1
        a.AppointmentID,
        a.AppointmentDateTime,
        a.Status,
        doc.*,
        pat.*
    FROM Appointment a
    INNER JOIN uv_Doctor doc ON a.DoctorID = doc.DoctorID
    INNER JOIN uv_Patient pat ON a.PatientID = pat.PatientID
    WHERE a.AppointmentID = @AppointmentID;

END